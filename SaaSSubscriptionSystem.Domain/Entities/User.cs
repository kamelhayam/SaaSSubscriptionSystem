namespace SaaSSubscriptionSystem.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public Tenant Tenant { get; set; } = null!;
        public string Role { get; set; } = "Admin";
    }
}
