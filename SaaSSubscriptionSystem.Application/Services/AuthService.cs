using Microsoft.EntityFrameworkCore;
using SaaSSubscriptionSystem.Application.Interfaces;
using SaaSSubscriptionSystem.Domain.Entities;
using SaaSSubscriptionSystem.Domain.Interfaces;

namespace SaaSSubscriptionSystem.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly ITenantService _tenantService;
        private readonly IAccountingService _accountingService;
        private readonly IJwtTokenGenerator _tokenGenerator;

        public AuthService(IUnitOfWork uow, ITenantService tenantService, IAccountingService accountingService, IJwtTokenGenerator tokenGenerator)
        {
            _uow = uow;
            _tenantService = tenantService;
            _accountingService = accountingService;
            _tokenGenerator = tokenGenerator;
        }

        public async Task<(Tenant tenant, User admin, string token)> RegisterAsync(string companyName, string domain, string adminEmail, string adminPassword)
        {
            var tenant = new Tenant { Name = companyName, Domain = domain };
            await _uow.Tenants.AddAsync(tenant);
            await _uow.SaveChangesAsync();

            _tenantService.SetTenantId(tenant.Id);
            await _accountingService.InitializeChartOfAccountsAsync();

            var adminUser = new User
            {
                Email = adminEmail,
                PasswordHash = adminPassword,
                Role = "Admin",
                TenantId = tenant.Id
            };

            await _uow.Users.AddAsync(adminUser);
            await _uow.SaveChangesAsync();

            var token = _tokenGenerator.GenerateToken(adminUser, tenant.Id);
            return (tenant, adminUser, token);
        }

        public async Task<(User user, string token)?> LoginAsync(string email, string password)
        {
            var user = await _uow.Users.QueryNoFilter()
                .Where(u => u.Email == email && u.PasswordHash == password)
                .FirstOrDefaultAsync();

            if (user == null) return null;

            var token = _tokenGenerator.GenerateToken(user, user.TenantId);
            return (user, token);
        }
    }

    // Interface lives in Application since it's a cross-cutting concern
    public interface IJwtTokenGenerator
    {
        string GenerateToken(User user, Guid tenantId);
    }
}
