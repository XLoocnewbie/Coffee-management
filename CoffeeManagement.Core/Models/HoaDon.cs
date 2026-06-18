using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManagement.Core.Models
{
    public class HoaDon
    {
        [Key]
        public int MaHD { get; set; }

        // Khách hàng
        [ForeignKey("KhachHang")]
        public string? KhachHangId { get; set; }
        public virtual ApplicationUser? KhachHang { get; set; }

        // Nhân viên
        [ForeignKey("NhanVien")]
        public string? NhanVienId { get; set; }
        public virtual ApplicationUser? NhanVien { get; set; }

        public DateTime NgayLap { get; set; } = DateTime.Now;

        public decimal TongTien { get; set; }

        public string HinhThucThanhToan { get; set; }

        public List<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }
}
