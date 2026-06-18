using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeManagement.Core.Models
{
	public class NguyenLieu
	{
		[Key]
		public int MaNL { get; set; }

		[Required(ErrorMessage = "Tên nguyên liệu không được bỏ trống")]
		[StringLength(100)]
		public string TenNL { get; set; }

		[Required]
		[StringLength(20)]
		public string DVT { get; set; }

		[Required]
		[Range(0, double.MaxValue)]
		[Column(TypeName = "decimal(18,2)")]
		public decimal DonGia { get; set; }

		// FK trỏ đến Kho
		public int MaKho { get; set; }

		[ForeignKey("MaKho")]
		public Kho Kho { get; set; }

		// Quan hệ 1-n với ChiTietNhapHang
		public ICollection<ChiTietNhapHang> ChiTietNhapHangs { get; set; } = new List<ChiTietNhapHang>();

		// Quan hệ n-n với SanPham
		public ICollection<SanPhamNguyenLieu> SanPhamNguyenLieus { get; set; } = new List<SanPhamNguyenLieu>();
	}
}