using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManagement.Core.Models
{
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được bỏ trống")]
        [StringLength(100, ErrorMessage = "Tên sản phẩm không được vượt quá 100 ký tự")]
        public string TenSP { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn loại sản phẩm.")]
        [Display(Name = "Loại sản phẩm")]
        public int MaLoaiSP { get; set; }

        // Navigation đến LoaiSanPham (nullable để tránh lỗi EF nếu thiếu dữ liệu)
        public LoaiSanPham? LoaiSanPham { get; set; }

        [Required(ErrorMessage = "Giá bán không được trống")]
        [Range(1000, 1000000, ErrorMessage = "Giá phải từ 1,000 đến 1,000,000")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá bán")]
        public decimal GiaBan { get; set; }

        [Required(ErrorMessage = "Đơn vị tính không được để trống")]
        [Display(Name = "Đơn vị tính")]
        public string DVT { get; set; } = "Ly";

        [Display(Name = "Hình ảnh")]
        public string? HinhAnh { get; set; }

        // Ảnh upload từ form, không lưu vào DB
        [NotMapped]
        [Display(Name = "Chọn ảnh")]
        public IFormFile? UploadedImage { get; set; }

        // Navigation: Chi tiết hóa đơn
        public List<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new();

        // Navigation: Nhiều-nhiều với Size (nếu có bảng trung gian)
        public List<Size> Sizes { get; set; } = new();

        // Dùng để bind từ View (không lưu DB)
        [NotMapped]
        public List<int> SelectedSizeIds { get; set; } = new();

        // Navigation: nguyên liệu
        public ICollection<SanPhamNguyenLieu> SanPhamNguyenLieus { get; set; } = new List<SanPhamNguyenLieu>();
    }
}
