using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaSSubscriptionSystem.Application.Interfaces;

namespace SaaSSubscriptionSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TenantsController : ControllerBase
    {
        private readonly ITenantQueryService _queryService;

        public TenantsController(ITenantQueryService queryService)
        {
            _queryService = queryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetTenants()
        {
            return Ok(await _queryService.GetAllAsync());
        }
    }
}
