using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManagement.Core.Models
{
    public class CartItem
    {
        [Key]
        public int CartItemId { get; set; }

        // Quan hệ với SanPham (bắt buộc)
        public int MaSP { get; set; }
        [ForeignKey("MaSP")]
        public SanPham SanPham { get; set; }

        // Quan hệ với Size (tùy chọn)
        public int? MaSize { get; set; } // Cho phép null
        [ForeignKey("MaSize")]
        public Size? Size { get; set; }

        // Quan hệ với GioHang
        public int GioHangId { get; set; }
        [ForeignKey("GioHangId")]
        public GioHang GioHang { get; set; }

        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaBan { get; set; }

        [NotMapped]
        public decimal ThanhTien => SoLuong * (GiaBan + (Size?.GiaSize ?? 0));
    }
}
