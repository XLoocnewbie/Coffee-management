using CoffeeManagement.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace CoffeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IEmailSender _emailSender;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AuthController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration,
        IEmailSender emailSender)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
            _emailSender = emailSender;
        }

        // ======================= REGISTER =======================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            if (await _userManager.FindByEmailAsync(model.Email) != null)
                return BadRequest("❌ Email already exists!");

            // ✅ Gán "No Name" nếu người dùng không nhập tên
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FullName = string.IsNullOrEmpty(model.FullName)? "Chưa cập nhật tên" : model.FullName
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            // ✅ Xác định role
            var role = string.IsNullOrEmpty(model.Role) ? "KhachHang" : model.Role;
            await _userManager.AddToRoleAsync(user, role);

            // ✅ Nếu là Quản lý → bắt xác thực email
            if (role == "QuanLy")
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var confirmLink = $"https://localhost:7074/api/auth/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(token)}";
                await _emailSender.SendEmailAsync(user.Email, "Xác nhận tài khoản Coffee Management",
                    $"<h3>Xin chào {user.FullName}</h3>" +
                    $"<p>Vui lòng xác nhận tài khoản bằng cách bấm vào link sau:</p>" +
                    $"<a href='{confirmLink}'>Xác nhận tài khoản</a>");

                return Ok("✅ Đăng ký thành công! Vui lòng kiểm tra email để xác nhận trước khi đăng nhập.");
            }
            else
            {
                // ✅ Các role khác: xác nhận sẵn
                user.EmailConfirmed = true;
                await _userManager.UpdateAsync(user);
                return Ok(new
                {
                    Message = "✅ Đăng ký thành công!",
                    FullName = user.FullName
                });
            }
        }

        // ======================= CONFIRM EMAIL =======================
        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return BadRequest("❌ User not found!");

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
                return Ok("✅ Email xác nhận thành công! Bạn có thể đăng nhập ngay.");
            else
                return BadRequest("❌ Token không hợp lệ hoặc đã hết hạn!");
        }

        // ======================= LOGIN =======================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Unauthorized("❌ Invalid login attempt (user not found).");

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, model.Password);
            if (!isPasswordValid)
                return Unauthorized("❌ Invalid login attempt (wrong password).");

            // 👉 Lấy role của user
            var roles = await _userManager.GetRolesAsync(user);

            // 👉 Nếu là Quản lý mà chưa xác nhận email → chặn đăng nhập
            if (roles.Contains("QuanLy") && !user.EmailConfirmed)
                return Unauthorized("⚠️ Quản lý phải xác thực email trước khi đăng nhập!");

            // ===== Claims =====
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty),
                new Claim(ClaimTypes.Email, user.Email ?? string.Empty),
                new Claim("FullName", user.FullName ?? "Chưa cập nhật tên"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in roles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }

            // ===== Sinh token =====
            var authSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JWT:Secret"])
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.Now.AddMinutes(
                    Convert.ToDouble(_configuration["JWT:AccessTokenExpirationMinutes"])
                ),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return Ok(new
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Expiration = token.ValidTo,
                Email = user.Email,
                fullName = user.FullName ?? "Chưa cập nhật tên", // ✅ thêm dòng này
                role = roles.FirstOrDefault() ?? "KhachHang"
            });
        }
    }

    // ======================= DTOs =======================
    public class RegisterDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string PhoneNumber { get; set; }
        public string? Role { get; set; } // ✅ Cho phép truyền role khi đăng ký
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
