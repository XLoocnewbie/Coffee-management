using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoffeeManagement.Core.Models
{
    public class ChiTietNhapHang
    {
        [Key]
        public int MaCTNH { get; set; }

        [ForeignKey("NhapHang")]
        public int MaNH { get; set; }
        public NhapHang NhapHang { get; set; }

        [ForeignKey("NguyenLieu")]
        public int MaNL { get; set; }
        public NguyenLieu NguyenLieu { get; set; }

        public int SoLuong { get; set; }

        public decimal GiaNhap { get; set; }

        public decimal ThanhTien => SoLuong * GiaNhap;
    }

}
