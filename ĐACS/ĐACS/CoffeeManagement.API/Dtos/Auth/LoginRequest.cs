// File: Models/Api/LoginRequest.cs
using System.ComponentModel.DataAnnotations;

namespace Coffee_management.Models.Api
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Tên đăng nhập hoặc Email là bắt buộc.")]
        public string UsernameOrEmail { get; set; }

        [Required(ErrorMessage = "Mật khẩu là bắt buộc.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool RememberMe { get; set; } = false;
    }
}