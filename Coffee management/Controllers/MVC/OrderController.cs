using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class OrderController : Controller
{
    private readonly IDatBanService _datBanService;
    private readonly IOrderService _orderService;
    private readonly ISanPhamService _sanPhamService;
    private readonly IBanService _banService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public OrderController(
        IDatBanService datBanService,
        IOrderService orderService,
        ISanPhamService sanPhamService,
        IBanService banService,
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context)
    {
        _datBanService = datBanService;
        _orderService = orderService;
        _sanPhamService = sanPhamService;
        _banService = banService;
        _userManager = userManager;
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }


    [HttpGet]
    public async Task<IActionResult> DatHang(int maBan)
    {
        var ban = await _banService.GetByIdAsync(maBan);
        if (ban == null) return NotFound();

        // SỬA: Load sản phẩm kèm thông tin loại
        var products = await _context.SanPhams
            .Include(p => p.LoaiSanPham) // Thêm dòng này
            .ToListAsync();

        // Lấy danh sách các loại sản phẩm duy nhất
        var categories = products
            .Select(p => p.LoaiSanPham?.TenLoai) // Lấy tên loại
            .Where(name => !string.IsNullOrEmpty(name))
            .Distinct()
            .ToList();

        ViewBag.MaBan = maBan;
        ViewBag.BanSo = ban.SoBan;
        ViewBag.Categories = categories;

        return View(products);
    }

    [HttpPost]
    public async Task<IActionResult> ChonBanOrder(int maBan)
    {
        var datBans = await _datBanService.GetAllAsync();

        foreach (var db in datBans.Where(db => db.MaBan == maBan && db.NgayDat.Date == DateTime.Now.Date))
        {
            var orders = await _context.Orders
                .Where(o => o.MaDatBan == db.MaDatBan)
                .ToListAsync();

            if (orders.Any())
            {
                TempData["Error"] = $"Bàn số {db.Ban?.SoBan} đã được đặt vào lúc {db.CaDat}. Vui lòng chọn bàn khác.";
                return RedirectToAction("Index");
            }
        }

        return RedirectToAction("DatHang", new { maBan });
    }

    [HttpPost]
    public async Task<IActionResult> XacNhanDatHang(int maBan, List<ChiTietOrder> chiTietOrders)
    {
        var currentUser = await _userManager.GetUserAsync(User);
        string? currentUserId = currentUser?.Id;

        if (string.IsNullOrEmpty(currentUserId))
        {
            return RedirectToAction("Login", "Identity/Account");
        }

        var validItems = chiTietOrders.Where(c => c.SoLuong > 0).ToList();

        if (!validItems.Any())
        {
            TempData["Error"] = "Vui lòng chọn ít nhất một món.";
            return RedirectToAction("DatHang", new { maBan });
        }

        var datBans = await _datBanService.GetAllAsync();
        var datBanTrongNgay = datBans.FirstOrDefault(db => db.MaBan == maBan && db.NgayDat.Date == DateTime.Now.Date);

        int maDatBan;

        if (datBanTrongNgay == null)
        {
            var newDatBan = new DatBan
            {
                MaBan = maBan,
                NgayDat = DateTime.Now.Date,
                CaDat = DateTime.Now.Hour switch
                {
                    >= 6 and < 12 => Ca.Sang,
                    >= 12 and < 18 => Ca.Chieu,
                    _ => Ca.Toi
                },
                KhachHangId = currentUserId
            };
            await _datBanService.AddAsync(newDatBan);
            maDatBan = newDatBan.MaDatBan;
        }
        else
        {
            maDatBan = datBanTrongNgay.MaDatBan;
        }

        // Sau khi tạo Order
        await _orderService.CreateOrderAsync(maDatBan, validItems);

        // Tính tổng tiền
        decimal tongTien = validItems.Sum(item => item.SoLuong * item.DonGia);

        // Ví dụ: lấy SDT từ form nhập (bạn cần thêm input nhập SDT khách hàng ở view `DatHang.cshtml`)
        string sdtKhachHang = Request.Form["SDT"].ToString();

        // Kiểm tra định dạng số điện thoại
        if (string.IsNullOrWhiteSpace(sdtKhachHang) || !sdtKhachHang.All(char.IsDigit))
        {
            TempData["Error"] = "Số điện thoại không hợp lệ";
            return RedirectToAction("DatHang", new { maBan });
        }

        // Cộng điểm hoặc tạo tài khoản
        try
        {
            await TichDiemHoacTaoKhachHangAsync(sdtKhachHang, tongTien);
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi tích điểm: {ex.Message}";
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> XoaDatBan(int id) // id là MaDatBan
    {
        // 1. Tìm đặt bàn theo MaDatBan
        var datBan = await _context.DatBans
            .Include(db => db.Orders) // Load các order liên quan
            .FirstOrDefaultAsync(db => db.MaDatBan == id);

        if (datBan == null) return NotFound();

        // 2. Cập nhật trạng thái bàn về trống (true)
        var ban = await _banService.GetByIdAsync(datBan.MaBan);
        if (ban != null)
        {
            ban.TrangThai = true;
            await _banService.UpdateAsync(ban); // Sử dụng service thay vì context
        }

        // 3. Ngắt quan hệ giữa Order và DatBan (giữ lại order)
        foreach (var order in datBan.Orders)
        {
            order.MaDatBan = null;
        }

        // 4. Xoá đặt bàn
        _context.DatBans.Remove(datBan);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    private async Task<ApplicationUser> TichDiemHoacTaoKhachHangAsync(string sdt, decimal tongTien)
    {
        // Tìm người dùng theo SDT (không phân biệt hoa thường)
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber != null && u.PhoneNumber.ToLower() == sdt.ToLower());

        if (user == null)
        {
            // Tạo email tạm hợp lệ
            string tempEmail = $"{sdt}@temporary-account.com";

            user = new ApplicationUser
            {
                UserName = tempEmail, // Sử dụng email tạm làm username
                Email = tempEmail,
                PhoneNumber = sdt,
                DiemTichLuy = 0,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, "Default@123");
            if (!result.Succeeded)
            {
                throw new Exception("Không thể tạo tài khoản mới: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }

        // Cộng điểm (1 điểm / 1000 VNĐ)
        int diemCong = (int)Math.Floor(tongTien / 1000);
        user.DiemTichLuy = (user.DiemTichLuy ?? 0) + diemCong;

        await _userManager.UpdateAsync(user);
        return user;
    }

}
