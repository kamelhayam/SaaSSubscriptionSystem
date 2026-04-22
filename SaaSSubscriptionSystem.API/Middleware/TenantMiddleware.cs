using SaaSSubscriptionSystem.Domain.Interfaces;

namespace SaaSSubscriptionSystem.API.Middleware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
        {
            var tenantClaim = context.User?.FindFirst("TenantId");
            if (tenantClaim != null && Guid.TryParse(tenantClaim.Value, out var tenantId))
            {
                tenantService.SetTenantId(tenantId);
            }

            await _next(context);
        }
    }
}
