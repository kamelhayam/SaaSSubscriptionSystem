using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaSSubscriptionSystem.Application.Interfaces;

namespace SaaSSubscriptionSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AccountingController : ControllerBase
    {
        private readonly IRevenueRecognitionService _recognitionService;
        private readonly IAccountQueryService _queryService;

        public AccountingController(IRevenueRecognitionService recognitionService, IAccountQueryService queryService)
        {
            _recognitionService = recognitionService;
            _queryService = queryService;
        }

        [HttpGet("accounts")]
        public async Task<IActionResult> GetAccounts()
        {
            return Ok(await _queryService.GetAccountsAsync());
        }

        [HttpGet("journal")]
        public async Task<IActionResult> GetJournalEntries()
        {
            return Ok(await _queryService.GetJournalEntriesAsync());
        }

        [HttpPost("recognize-revenue")]
        public async Task<IActionResult> RecognizeRevenue()
        {
            await _recognitionService.RecognizeRevenueAsync();
            return Ok("Revenue recognition process completed.");
        }
    }
}
