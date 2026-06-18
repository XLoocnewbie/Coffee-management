using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManagement.Core.Models
{
    public class Kho
    {
        [Key]
        public int MaKho { get; set; }

		// Một kho có nhiều nguyên liệu
		public ICollection<NguyenLieu> NguyenLieus { get; set; } = new List<NguyenLieu>();

		[Required]
        [Range(0, double.MaxValue, ErrorMessage = "Số lượng phải >= 0")]
        public double SoLuongTon { get; set; }

        public DateTime NgayCapNhat { get; set; } = DateTime.Now;

        [StringLength(255)]
        public string? GhiChu { get; set; }
    }
}
