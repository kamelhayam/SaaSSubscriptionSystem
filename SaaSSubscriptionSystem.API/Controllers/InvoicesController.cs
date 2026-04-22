using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaSSubscriptionSystem.Application.Interfaces;

namespace SaaSSubscriptionSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InvoicesController : ControllerBase
    {
        private readonly IBillingService _billingService;
        private readonly IInvoiceQueryService _queryService;

        public InvoicesController(IBillingService billingService, IInvoiceQueryService queryService)
        {
            _billingService = billingService;
            _queryService = queryService;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateInvoices()
        {
            await _billingService.GenerateInvoicesAsync();
            return Ok("Invoices generated successfully.");
        }

        [HttpGet]
        public async Task<IActionResult> GetInvoices()
        {
            return Ok(await _queryService.GetAllAsync());
        }
    }
}
