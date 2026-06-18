using CoffeeManagement.Core.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;


namespace Coffee_management.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RevenueApiController : ControllerBase
    {
        private readonly IRevenueService _revenueService;

        public RevenueApiController(IRevenueService revenueService)
        {
            _revenueService = revenueService;
        }

        [HttpGet("daily")]
        public async Task<IActionResult> GetDailyRevenue()
        {
            var data = await _revenueService.GetDailyRevenueAsync();
            return Ok(data);
        }

        [HttpGet("weekly")]
        public async Task<IActionResult> GetWeeklyRevenue()
        {
            var data = await _revenueService.GetWeeklyRevenueAsync();
            return Ok(data);
        }

        [HttpGet("by-product")]
        public async Task<IActionResult> GetRevenueByProduct()
        {
            var data = await _revenueService.GetRevenueByProductAsync();
            return Ok(data);
        }

        [HttpGet("product/{maSP}/daily")]
        public async Task<IActionResult> GetRevenueByProductDaily(int maSP)
        {
            var data = await _revenueService.GetRevenueByProductDetailAsync(maSP);
            return Ok(data);
        }

        [HttpGet("product/{maSP}/weekly")]
        public async Task<IActionResult> GetRevenueByProductWeekly(int maSP)
        {
            var data = await _revenueService.GetWeeklyRevenueByProductAsync(maSP);
            return Ok(data);
        }
    }
}
