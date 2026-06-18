using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace CoffeeManagement.Core.Models
{
    public class ChiTietHoaDon
    {
        [Key]
        public int MaCTHD { get; set; }

        [ForeignKey("HoaDon")]
        public int MaHD { get; set; }
        public HoaDon HoaDon { get; set; }

        [ForeignKey("SanPham")]
        public int MaSP { get; set; }
        public SanPham SanPham { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int SoLuong { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán không thể âm")]
        public decimal GiaBan { get; set; }

        [NotMapped]
        public decimal ThanhTien => SoLuong * GiaBan;
    }

}
