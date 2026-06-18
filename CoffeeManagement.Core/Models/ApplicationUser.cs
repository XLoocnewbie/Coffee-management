using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CoffeeManagement.Core.Models
{
    public class ApplicationUser : IdentityUser
    {
        [MaxLength(100)]
        public string FullName { get; set; } = "No Name"; // ✅ mặc định tránh NULL
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }

        [MaxLength(500)]
        public string? DiaChi { get; set; }

        [MaxLength(500)]
        public string? AvatarUrl { get; set; }

        // Thông tin riêng cho khách hàng / nhân viên
        public int? DiemTichLuy { get; set; }

        [Precision(18, 2)]
        public decimal? Luong { get; set; }

        // Navigation properties
        public virtual GioHang? GioHang { get; set; }
        public virtual ICollection<HoaDon> HoaDonsAsCustomer { get; set; } = new List<HoaDon>();
        public virtual ICollection<HoaDon> HoaDonsAsEmployee { get; set; } = new List<HoaDon>();
        public virtual ICollection<DatBan> DatBans { get; set; } = new List<DatBan>();

        // Quan hệ 1 user - nhiều RefreshToken
        public virtual ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
