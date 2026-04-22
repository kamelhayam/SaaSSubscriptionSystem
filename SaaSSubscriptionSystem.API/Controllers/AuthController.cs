using Microsoft.AspNetCore.Mvc;
using SaaSSubscriptionSystem.Application.Interfaces;

namespace SaaSSubscriptionSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(string companyName, string domain, string adminEmail, string adminPassword)
        {
            var result = await _authService.RegisterAsync(companyName, domain, adminEmail, adminPassword);
            return Ok(new
            {
                Token = result.token,
                Tenant = new { result.tenant.Id, result.tenant.Name, result.tenant.Domain },
                Admin = new { result.admin.Id, result.admin.Email, result.admin.Role }
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string email, string password)
        {
            var result = await _authService.LoginAsync(email, password);
            if (result == null)
                return Unauthorized("Invalid email or password.");

            return Ok(new
            {
                Token = result.Value.token,
                TenantId = result.Value.user.TenantId,
                UserId = result.Value.user.Id,
                Role = result.Value.user.Role
            });
        }
    }
}
