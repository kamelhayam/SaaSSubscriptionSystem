using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaSSubscriptionSystem.Application.Interfaces;

namespace SaaSSubscriptionSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly IBillingService _billingService;
        private readonly IPaymentQueryService _queryService;

        public PaymentsController(IBillingService billingService, IPaymentQueryService queryService)
        {
            _billingService = billingService;
            _queryService = queryService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterPayment(Guid invoiceId, decimal amount)
        {
            try
            {
                await _billingService.RegisterPaymentAsync(invoiceId, amount);
                return Ok("Payment registered successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetPayments()
        {
            return Ok(await _queryService.GetAllAsync());
        }
    }
}
