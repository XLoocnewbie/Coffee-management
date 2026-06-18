using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Coffee_management.Controllers.MVC
{
    public class SanPhamController : Controller
    {
        private readonly ISanPhamService _sanPhamService;
        private readonly ApplicationDbContext _context;

        public SanPhamController(ISanPhamService sanPhamService, ApplicationDbContext context)
        {
            _sanPhamService = sanPhamService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var list = await _sanPhamService.GetAllAsync();
            return View(list);
        }

        public IActionResult Create()
        {
            ViewBag.LoaiSanPhams = new SelectList(_context.LoaiSanPhams.ToList(), "MaLoaiSP", "TenLoai");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] SanPham sanPham)
        {
            if (!ModelState.IsValid)
            {
                // Load lại ViewBag nếu form không hợp lệ
                ViewBag.LoaiSanPhams = new SelectList(_context.LoaiSanPhams.ToList(), "MaLoaiSP", "TenLoai");
                return View(sanPham); // Trả lại view để người dùng chỉnh sửa
            }

            // Xử lý upload ảnh
            if (sanPham.UploadedImage != null && sanPham.UploadedImage.Length > 0)
            {
                var fileName = Path.GetFileNameWithoutExtension(sanPham.UploadedImage.FileName);
                var extension = Path.GetExtension(sanPham.UploadedImage.FileName);
                var newFileName = $"{fileName}_{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", newFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await sanPham.UploadedImage.CopyToAsync(stream);
                }

                sanPham.HinhAnh = "/images/" + newFileName;
            }

            await _sanPhamService.AddAsync(sanPham);
            return RedirectToAction("Index");
        }

    }
}
