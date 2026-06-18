using System.ComponentModel.DataAnnotations;

namespace CoffeeManagement.Core.Models
{
    public class LoaiSanPham
    {
        [Key]
        public int MaLoaiSP { get; set; }

        [Required, MaxLength(50)]
        public string TenLoai { get; set; }

        public List<SanPham> SanPhams { get; set; } = new List<SanPham>();
    }

}
