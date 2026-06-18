// File: Models/Api/LoginResponse.cs
namespace Coffee_management.Models.Api
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; } // Thêm trường này
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public List<string>? Roles { get; set; }
        public DateTime? RefreshTokenExpiration { get; set; } // Thêm trường này
    }
}