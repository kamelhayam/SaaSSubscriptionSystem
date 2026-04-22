using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaSSubscriptionSystem.Application.Interfaces;
using SaaSSubscriptionSystem.Domain.Enums;

namespace SaaSSubscriptionSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PlansController : ControllerBase
    {
        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }

        [HttpPost]
        public async Task<IActionResult> CreatePlan(string name, decimal price, BillingCycle cycle)
        {
            return Ok(await _planService.CreateAsync(name, price, cycle));
        }

        [HttpGet]
        public async Task<IActionResult> GetPlans()
        {
            return Ok(await _planService.GetAllAsync());
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlan(Guid id, string name, decimal price, BillingCycle cycle)
        {
            var plan = await _planService.UpdateAsync(id, name, price, cycle);
            if (plan == null) return NotFound();
            return Ok(plan);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlan(Guid id)
        {
            var success = await _planService.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
