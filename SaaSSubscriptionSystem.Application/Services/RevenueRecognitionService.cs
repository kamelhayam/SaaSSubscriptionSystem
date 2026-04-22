using Microsoft.EntityFrameworkCore;
using SaaSSubscriptionSystem.Application.Interfaces;
using SaaSSubscriptionSystem.Domain.Enums;
using SaaSSubscriptionSystem.Domain.Interfaces;

namespace SaaSSubscriptionSystem.Application.Services
{
    public class RevenueRecognitionService : IRevenueRecognitionService
    {
        private readonly IUnitOfWork _uow;
        private readonly IAccountingService _accountingService;

        public RevenueRecognitionService(IUnitOfWork uow, IAccountingService accountingService)
        {
            _uow = uow;
            _accountingService = accountingService;
        }

        public async Task RecognizeRevenueAsync()
        {
            var subscriptions = await _uow.Subscriptions.Query()
                .Include(s => s.Plan)
                .Where(s => s.IsActive)
                .ToListAsync();

            var deferredAccount = await _uow.Accounts.FirstOrDefaultAsync(a => a.Name == "Deferred Revenue");
            var earnedAccount = await _uow.Accounts.FirstOrDefaultAsync(a => a.Name == "Earned Revenue");
            if (deferredAccount == null || earnedAccount == null) return;

            foreach (var sub in subscriptions)
            {
                decimal amountToRecognize = sub.Plan.Cycle == BillingCycle.Monthly
                    ? sub.Plan.Price
                    : sub.Plan.Price / 12;

                if (amountToRecognize == 0) continue;

                var entries = new List<(Guid accountId, decimal debit, decimal credit)>
                {
                    (deferredAccount.Id, amountToRecognize, 0),
                    (earnedAccount.Id, 0, amountToRecognize)
                };

                await _accountingService.PostTransactionAsync(
                    $"Revenue Recognition for Sub {sub.Id}",
                    sub.Id.ToString(),
                    entries);
            }
        }
    }
}
