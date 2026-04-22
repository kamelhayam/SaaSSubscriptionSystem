namespace SaaSSubscriptionSystem.Domain.Interfaces
{
    public interface ITenantService
    {
        Guid? TenantId { get; }
        void SetTenantId(Guid tenantId);
    }
}
