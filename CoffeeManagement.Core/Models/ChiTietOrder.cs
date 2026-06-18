using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoffeeManagement.Core.Models
{
    public class ChiTietOrder
    {
        [Key]
        public int MaChiTietOrder { get; set; }

        [Required]
        [ForeignKey(nameof(Order))]
        public int? MaOrder { get; set; }
        public virtual Order Order { get; set; }

        [Required]
        [ForeignKey(nameof(SanPham))]
        public int MaSP { get; set; }
        public virtual SanPham SanPham { get; set; }

        [Required]
        public int SoLuong { get; set; }

        [Required]
        public decimal DonGia { get; set; }  // Giá tại thời điểm đặt

        [NotMapped]
        public decimal ThanhTien => SoLuong * DonGia;
    }
}
