using Microsoft.EntityFrameworkCore;
using SaaSSubscriptionSystem.Application.Interfaces;
using SaaSSubscriptionSystem.Domain.Entities;
using SaaSSubscriptionSystem.Domain.Interfaces;

namespace SaaSSubscriptionSystem.Application.Services
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _uow;

        public ReportService(IUnitOfWork uow) => _uow = uow;

        public async Task<object> GetIncomeStatementAsync(DateTime? from, DateTime? to)
        {
            var startDate = from ?? DateTime.MinValue;
            var endDate = to ?? DateTime.MaxValue;

            var revenueAccount = await _uow.Accounts.FirstOrDefaultAsync(a => a.Name == "Earned Revenue");
            if (revenueAccount == null) throw new InvalidOperationException("Revenue account not found.");

            var totalRevenue = await _uow.LedgerEntries.Query()
                .Include(e => e.JournalEntry)
                .Where(e => e.AccountId == revenueAccount.Id
                    && e.JournalEntry.EntryDate >= startDate
                    && e.JournalEntry.EntryDate <= endDate)
                .SumAsync(e => e.Credit - e.Debit);

            return new
            {
                Period = $"{startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}",
                TotalSubscriptionRevenue = totalRevenue
            };
        }

        public async Task<object> GetBalanceSheetAsync()
        {
            var cash = await _uow.Accounts.FirstOrDefaultAsync(a => a.Name == "Cash");
            var ar = await _uow.Accounts.FirstOrDefaultAsync(a => a.Name == "Accounts Receivable");
            var deferred = await _uow.Accounts.FirstOrDefaultAsync(a => a.Name == "Deferred Revenue");

            return new
            {
                Assets = new
                {
                    Cash = cash?.Balance ?? 0,
                    AccountsReceivable = ar?.Balance ?? 0,
                    TotalAssets = (cash?.Balance ?? 0) + (ar?.Balance ?? 0)
                },
                Liabilities = new
                {
                    DeferredRevenue = deferred?.Balance ?? 0,
                    TotalLiabilities = deferred?.Balance ?? 0
                }
            };
        }
    }

    public class AccountQueryService : IAccountQueryService
    {
        private readonly IUnitOfWork _uow;

        public AccountQueryService(IUnitOfWork uow) => _uow = uow;

        public async Task<IEnumerable<Account>> GetAccountsAsync() =>
            await _uow.Accounts.GetAllAsync();

        public async Task<IEnumerable<JournalEntry>> GetJournalEntriesAsync() =>
            await _uow.JournalEntries.Query()
                .Include(j => j.Entries).ThenInclude(e => e.Account)
                .ToListAsync();
    }

    public class InvoiceQueryService : IInvoiceQueryService
    {
        private readonly IUnitOfWork _uow;
        public InvoiceQueryService(IUnitOfWork uow) => _uow = uow;
        public async Task<IEnumerable<Invoice>> GetAllAsync() => await _uow.Invoices.GetAllAsync();
    }

    public class PaymentQueryService : IPaymentQueryService
    {
        private readonly IUnitOfWork _uow;
        public PaymentQueryService(IUnitOfWork uow) => _uow = uow;
        public async Task<IEnumerable<Payment>> GetAllAsync() => await _uow.Payments.GetAllAsync();
    }

    public class TenantQueryService : ITenantQueryService
    {
        private readonly IUnitOfWork _uow;
        public TenantQueryService(IUnitOfWork uow) => _uow = uow;
        public async Task<IEnumerable<Tenant>> GetAllAsync() => await _uow.Tenants.GetAllAsync();
    }
}
