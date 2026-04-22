using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SaaSSubscriptionSystem.Application.Interfaces;
using SaaSSubscriptionSystem.Application.Services;
using SaaSSubscriptionSystem.Domain.Interfaces;
using SaaSSubscriptionSystem.Infrastructure.Data;
using SaaSSubscriptionSystem.Infrastructure.Repositories;
using SaaSSubscriptionSystem.Infrastructure.Services;

namespace SaaSSubscriptionSystem.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<ITenantService, TenantService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

            return services;
        }

        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IPlanService, PlanService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();
            services.AddScoped<IAccountingService, AccountingService>();
            services.AddScoped<IBillingService, BillingService>();
            services.AddScoped<IRevenueRecognitionService, RevenueRecognitionService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IAccountQueryService, AccountQueryService>();
            services.AddScoped<IInvoiceQueryService, InvoiceQueryService>();
            services.AddScoped<IPaymentQueryService, PaymentQueryService>();
            services.AddScoped<ITenantQueryService, TenantQueryService>();

            return services;
        }
    }
}
