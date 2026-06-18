using CoffeeManagement.Core.Dtos;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Coffee_management.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class SanPhamApiController : ControllerBase
    {
        private readonly ISanPhamService _sanPhamService;
        private readonly IWebHostEnvironment _env;

        public SanPhamApiController(ISanPhamService sanPhamService, IWebHostEnvironment env)
        {
            _sanPhamService = sanPhamService;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var sanPhams = await _sanPhamService.GetAllAsync();

            var result = sanPhams.Select(sp => new
            {
                tenSP = sp.TenSP,
                giaBan = sp.GiaBan,
                dvt = sp.DVT,
                hinhAnh = sp.HinhAnh,
                loaiSanPham = sp.LoaiSanPham == null ? null : new
                {
                    tenLoai = sp.LoaiSanPham.TenLoai
                }
            });

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] SanPhamCreateDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Xử lý lưu file ảnh (nếu có)
            string imagePath = null;
            if (dto.UploadedImage != null && dto.UploadedImage.Length > 0)
            {
                var uploads = Path.Combine(_env.WebRootPath, "images");
                var fileName = Path.GetFileNameWithoutExtension(dto.UploadedImage.FileName);
                var extension = Path.GetExtension(dto.UploadedImage.FileName);
                var uniqueName = $"{fileName}_{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploads, uniqueName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await dto.UploadedImage.CopyToAsync(stream);
                }

                imagePath = $"/images/{uniqueName}";
            }

            var sanPham = new SanPham
            {
                TenSP = dto.TenSP,
                MaLoaiSP = dto.MaLoaiSP,
                GiaBan = dto.GiaBan,
                DVT = dto.DVT,
                HinhAnh = imagePath
            };

            await _sanPhamService.AddAsync(sanPham);
            return Ok(new { message = "Tạo sản phẩm thành công", sanPham });
        }
    }
}
