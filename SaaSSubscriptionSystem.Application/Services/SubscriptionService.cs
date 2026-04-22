using SaaSSubscriptionSystem.Application.Interfaces;
using SaaSSubscriptionSystem.Domain.Entities;
using SaaSSubscriptionSystem.Domain.Interfaces;

namespace SaaSSubscriptionSystem.Application.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly IUnitOfWork _uow;

        public SubscriptionService(IUnitOfWork uow) => _uow = uow;

        public async Task<Subscription> CreateSubscriptionAsync(Guid customerId, Guid planId)
        {
            var plan = await _uow.Plans.GetByIdAsync(planId)
                ?? throw new InvalidOperationException("Plan not found.");

            var subscription = new Subscription
            {
                CustomerId = customerId,
                PlanId = planId,
                StartDate = DateTime.UtcNow,
                IsActive = true
            };

            await _uow.Subscriptions.AddAsync(subscription);
            await _uow.SaveChangesAsync();
            return subscription;
        }
    }
}
