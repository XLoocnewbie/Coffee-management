using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManagement.Core.Models
{
    public enum Ca
    {
        Sang = 0,
        Chieu = 1,
        Toi = 2
    }

    public class DatBan
    {
        [Key]
        public int MaDatBan { get; set; }

        // Liên kết với ApplicationUser (người đặt bàn)
        [Required(ErrorMessage = "Vui lòng chọn khách hàng")]
        [ForeignKey(nameof(KhachHang))]
        public string KhachHangId { get; set; }

        public virtual ApplicationUser? KhachHang { get; set; }

        // Bàn được đặt
        [Required]
        [ForeignKey(nameof(Ban))]
        public int MaBan { get; set; }

        public virtual Ban Ban { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày đặt")]
        public DateTime NgayDat { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ca đặt")]
        public Ca CaDat { get; set; }

        // Thêm dòng sau để thiết lập mối quan hệ 1-nhiều với Order
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
