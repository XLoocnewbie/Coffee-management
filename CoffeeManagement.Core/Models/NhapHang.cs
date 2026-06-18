using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoffeeManagement.Core.Models
{
    public class NhapHang
    {
        [Key]
        public int MaNH { get; set; }

        [ForeignKey("NhaCungCap")]
        public int MaNCC { get; set; }
        public NhaCungCap NhaCungCap { get; set; }

        public DateTime NgayNhap { get; set; } = DateTime.Now;
        public decimal TongTien { get; set; }

        public List<ChiTietNhapHang> ChiTietNhapHangs { get; set; } = new List<ChiTietNhapHang>();

        // Thêm thuộc tính này để tránh lỗi
        public List<NguyenLieu> NguyenLieus { get; set; } = new List<NguyenLieu>();
    }

}
