using CoffeeManagement.Core.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

public class RevenueController : Controller
{
    private readonly IRevenueService _revenueService;

    public RevenueController(IRevenueService revenueService)
    {
        _revenueService = revenueService;
    }

    public IActionResult Index()
    {
        return RedirectToAction("ThongKeTheoMon");
    }

    // Thống kê doanh thu theo ngày hoặc tuần (tổng doanh thu)
    public async Task<IActionResult> ThongKe(string type = "daily")
    {
        ViewBag.Type = type;

        if (type == "weekly")
        {
            var data = await _revenueService.GetWeeklyRevenueAsync();
            return View("ThongKe", data);
        }
        else
        {
            var data = await _revenueService.GetDailyRevenueAsync();
            return View("ThongKe", data);
        }
    }

    // ✅ Gọi danh sách doanh thu theo món
    public async Task<IActionResult> ThongKeTheoMon()
    {
        var data = await _revenueService.GetRevenueByProductAsync();
        ViewBag.Mode = "list";
        return View("ThongKeTheoMon", data);
    }

    // ✅ Gọi chi tiết doanh thu theo từng món (theo ngày hoặc tuần)
    public async Task<IActionResult> ChiTietMon(int maSP, string type = "daily")
    {
        ViewBag.Type = type;
        ViewBag.Mode = "detail";
        ViewBag.MaSP = maSP;

        var data = type == "weekly"
            ? await _revenueService.GetWeeklyRevenueByProductAsync(maSP)
            : await _revenueService.GetRevenueByProductDetailAsync(maSP);

        return View("ThongKeTheoMon", data); // Dùng lại view gộp
    }
}
