using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaaSSubscriptionSystem.Application.Interfaces;

namespace SaaSSubscriptionSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("income-statement")]
        public async Task<IActionResult> GetIncomeStatement(DateTime? from, DateTime? to)
        {
            return Ok(await _reportService.GetIncomeStatementAsync(from, to));
        }

        [HttpGet("balance-sheet")]
        public async Task<IActionResult> GetBalanceSheet()
        {
            return Ok(await _reportService.GetBalanceSheetAsync());
        }
    }
}
