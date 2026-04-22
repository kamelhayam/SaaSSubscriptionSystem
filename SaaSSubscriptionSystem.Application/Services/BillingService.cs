using Microsoft.EntityFrameworkCore;
using SaaSSubscriptionSystem.Application.Interfaces;
using SaaSSubscriptionSystem.Domain.Entities;
using SaaSSubscriptionSystem.Domain.Enums;
using SaaSSubscriptionSystem.Domain.Interfaces;

namespace SaaSSubscriptionSystem.Application.Services
{
    public class BillingService : IBillingService
    {
        private readonly IUnitOfWork _uow;
        private readonly IAccountingService _accountingService;

        public BillingService(IUnitOfWork uow, IAccountingService accountingService)
        {
            _uow = uow;
            _accountingService = accountingService;
        }

        public async Task GenerateInvoicesAsync()
        {
            var subscriptions = await _uow.Subscriptions.Query()
                .Include(s => s.Plan)
                .Where(s => s.IsActive)
                .ToListAsync();

            foreach (var sub in subscriptions)
            {
                var invoice = new Invoice
                {
                    SubscriptionId = sub.Id,
                    Amount = sub.Plan.Price,
                    DueDate = DateTime.UtcNow.AddDays(7),
                    IsPaid = false
                };

                await _uow.Invoices.AddAsync(invoice);
                await _uow.SaveChangesAsync();

                var arAccount = await _uow.Accounts.FirstOrDefaultAsync(a => a.Name == "Accounts Receivable");
                var deferredAccount = await _uow.Accounts.FirstOrDefaultAsync(a => a.Name == "Deferred Revenue");

                if (arAccount == null || deferredAccount == null) continue;

                var entries = new List<(Guid accountId, decimal debit, decimal credit)>
                {
                    (arAccount.Id, invoice.Amount, 0),
                    (deferredAccount.Id, 0, invoice.Amount)
                };

                await _accountingService.PostTransactionAsync(
                    $"Invoice generation for Subscription {sub.Id}",
                    invoice.Id.ToString(),
                    entries);
            }
        }

        public async Task RegisterPaymentAsync(Guid invoiceId, decimal amount)
        {
            var invoice = await _uow.Invoices.GetByIdAsync(invoiceId)
                ?? throw new InvalidOperationException("Invoice not found.");

            var payment = new Payment { InvoiceId = invoiceId, Amount = amount };
            await _uow.Payments.AddAsync(payment);
            invoice.IsPaid = true;
            _uow.Invoices.Update(invoice);
            await _uow.SaveChangesAsync();

            var cashAccount = await _uow.Accounts.FirstOrDefaultAsync(a => a.Name == "Cash");
            var arAccount = await _uow.Accounts.FirstOrDefaultAsync(a => a.Name == "Accounts Receivable");
            if (cashAccount == null || arAccount == null) return;

            var entries = new List<(Guid accountId, decimal debit, decimal credit)>
            {
                (cashAccount.Id, amount, 0),
                (arAccount.Id, 0, amount)
            };

            await _accountingService.PostTransactionAsync(
                $"Payment received for Invoice {invoiceId}",
                payment.Id.ToString(),
                entries);
        }
    }
}
