using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace CoffeeManagement.Core.Models
{ 
    public class Order
    {
        [Key]
        public int MaOrder { get; set; }

        [Required]
        [ForeignKey(nameof(DatBan))]
        public int? MaDatBan { get; set; }
        public virtual DatBan? DatBan { get; set; }

        public DateTime NgayOrder { get; set; } = DateTime.Now;

        public virtual ICollection<ChiTietOrder> ChiTietOrders { get; set; } = new List<ChiTietOrder>();

        public decimal TongTien => ChiTietOrders.Sum(c => c.SoLuong * c.DonGia);
    }

}
