using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManagement.Core.Models
{
	public class SanPhamNguyenLieu
	{
		// Composite Primary Key (SanPhamId + NguyenLieuId)
		[Key, Column(Order = 0)]
		public int SanPhamId { get; set; }

		[Key, Column(Order = 1)]
		public int NguyenLieuId { get; set; }

		[Required]
		[Range(0.01, double.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
		public double SoLuong { get; set; } // Số lượng nguyên liệu cần cho 1 sản phẩm

		// Navigation properties
		[ForeignKey("SanPhamId")]
		public SanPham SanPham { get; set; }

		[ForeignKey("NguyenLieuId")]
		public NguyenLieu NguyenLieu { get; set; }
	}
}