using SaaSSubscriptionSystem.Domain.Interfaces;

namespace SaaSSubscriptionSystem.Infrastructure.Services
{
    public class TenantService : ITenantService
    {
        public Guid? TenantId { get; private set; }

        public void SetTenantId(Guid tenantId)
        {
            TenantId = tenantId;
        }
    }
}
