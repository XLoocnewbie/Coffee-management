using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManagement.Core.Models
{
    public class Size
    {
        [Key]
        public int MaSize { get; set; }

        [Required(ErrorMessage = "Tên size không được trống")]
        public string TenSize { get; set; }

        [Required(ErrorMessage = "Giá size không được trống")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal GiaSize { get; set; }

        // Quan hệ với SanPham (bắt buộc)
        public int MaSP { get; set; }
        [ForeignKey("MaSP")]
        public SanPham SanPham { get; set; }
    }
}
