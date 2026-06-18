using System.ComponentModel.DataAnnotations;

namespace CoffeeManagement.Core.Models
{
    public class NhaCungCap
    {
        [Key]
        public int MaNCC { get; set; }

        [Required, MaxLength(100)]
        public string TenNCC { get; set; }

        public string SDT { get; set; }

        public string Email { get; set; }

        public string DiaChi { get; set; }

        public List<NhapHang> NhapHangs { get; set; } = new List<NhapHang>();
    }

}
