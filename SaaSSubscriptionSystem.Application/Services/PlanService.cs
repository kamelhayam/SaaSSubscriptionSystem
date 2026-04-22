using SaaSSubscriptionSystem.Application.Interfaces;
using SaaSSubscriptionSystem.Domain.Entities;
using SaaSSubscriptionSystem.Domain.Enums;
using SaaSSubscriptionSystem.Domain.Interfaces;

namespace SaaSSubscriptionSystem.Application.Services
{
    public class PlanService : IPlanService
    {
        private readonly IUnitOfWork _uow;

        public PlanService(IUnitOfWork uow) => _uow = uow;

        public async Task<Plan> CreateAsync(string name, decimal price, BillingCycle cycle)
        {
            var plan = new Plan { Name = name, Price = price, Cycle = cycle };
            await _uow.Plans.AddAsync(plan);
            await _uow.SaveChangesAsync();
            return plan;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync() =>
            await _uow.Plans.GetAllAsync();

        public async Task<Plan?> UpdateAsync(Guid id, string name, decimal price, BillingCycle cycle)
        {
            var plan = await _uow.Plans.GetByIdAsync(id);
            if (plan == null) return null;
            plan.Name = name;
            plan.Price = price;
            plan.Cycle = cycle;
            _uow.Plans.Update(plan);
            await _uow.SaveChangesAsync();
            return plan;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var plan = await _uow.Plans.GetByIdAsync(id);
            if (plan == null) return false;
            _uow.Plans.Remove(plan);
            await _uow.SaveChangesAsync();
            return true;
        }
    }
}
