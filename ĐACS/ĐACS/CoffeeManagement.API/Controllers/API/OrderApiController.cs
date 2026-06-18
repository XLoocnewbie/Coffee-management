using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Route("api/[controller]")]
[ApiController]
public class OrderApiController : ControllerBase
{
    private readonly IDatBanService _datBanService;
    private readonly IBanService _banService;
    private readonly ApplicationDbContext _context;

    public OrderApiController(
        IDatBanService datBanService,
        IBanService banService,
        ApplicationDbContext context)
    {
        _datBanService = datBanService;
        _banService = banService;
        _context = context;
    }

    // OrderApiController.cs
    [HttpGet("GetBans")]
    public async Task<IActionResult> GetBans()
    {
        var bans = await _banService.GetAllAsync();
        return Ok(bans.ToList()); // Ép sang list ở đây
    }


    [HttpGet("GetDatBanHomNay")]
    public async Task<IActionResult> GetDatBanHomNay()
    {
        var datBans = await _datBanService.GetAllAsync();
        var datBanHomNay = datBans
            .Where(db => db.NgayDat.Date == DateTime.Now.Date)
            .ToList();

        return Ok(datBanHomNay);
    }

    [HttpGet("GetSanPhamsWithCategory")]
    public async Task<IActionResult> GetSanPhamsWithCategory()
    {
        var products = await _context.SanPhams
            .Include(p => p.LoaiSanPham)
            .Select(p => new
            {
                p.MaSP,
                p.TenSP,
                p.GiaBan,
                p.HinhAnh,
                Loai = p.LoaiSanPham != null ? p.LoaiSanPham.TenLoai : "Không xác định"
            })
            .ToListAsync();

        return Ok(products);
    }

}
