using System.ComponentModel.DataAnnotations;

namespace CoffeeManagement.Core.Models.ViewModels
{
	public class RegisterViewModel
	{
		[Required(ErrorMessage = "Họ tên là bắt buộc.")]
		[Display(Name = "Họ tên")]
		public string HoTen { get; set; }

		[Required(ErrorMessage = "Số điện thoại là bắt buộc.")]
		[Display(Name = "Số điện thoại")]
		public string SDT { get; set; }

		[Display(Name = "Địa chỉ")]
		public string DiaChi { get; set; }

		[Required(ErrorMessage = "Email là bắt buộc.")]
		[EmailAddress(ErrorMessage = "Email không hợp lệ.")]
		[Display(Name = "Email")]
		public string Email { get; set; }

		[Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
		[DataType(DataType.Password)]
		[Display(Name = "Mật khẩu")]
		public string Password { get; set; }

		[Required(ErrorMessage = "Xác nhận mật khẩu là bắt buộc.")]
		[DataType(DataType.Password)]
		[Display(Name = "Xác nhận mật khẩu")]
		[Compare("Password", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
		public string ConfirmPassword { get; set; }
	}
}
