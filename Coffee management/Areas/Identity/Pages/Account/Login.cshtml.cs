using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Coffee_management.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly ILogger<LoginModel> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public LoginModel(ILogger<LoginModel> logger, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!ModelState.IsValid)
                return Page();

            try
            {
                var client = _httpClientFactory.CreateClient();
                var apiBaseUrl = _configuration["ApiSettings:BaseUrl"];
                client.BaseAddress = new Uri(apiBaseUrl);

                var loginRequest = new
                {
                    Email = Input.Email,
                    Password = Input.Password
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(loginRequest),
                    Encoding.UTF8,
                    "application/json");

                var response = await client.PostAsync("api/auth/login", content);

                var rawResponse = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Login API response ({StatusCode}): {Raw}", response.StatusCode, rawResponse);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Login failed: {Error}", rawResponse);
                    ModelState.AddModelError(string.Empty, $"❌ Invalid login attempt: {rawResponse}");
                    return Page();
                }

                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(rawResponse,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (loginResponse != null && !string.IsNullOrEmpty(loginResponse.Token))
                {
                    HttpContext.Session.SetString("JWTToken", loginResponse.Token);
                    HttpContext.Session.SetString("UserEmail", loginResponse.Email ?? Input.Email);

                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(loginResponse.Token);

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, loginResponse.Email ?? Input.Email),
                        new Claim(ClaimTypes.Email, loginResponse.Email ?? Input.Email)
                    };

                    var roleClaims = jwtToken.Claims.Where(c => c.Type == ClaimTypes.Role).ToList();
                    claims.AddRange(roleClaims);
                    claims.AddRange(jwtToken.Claims);

                    var claimsIdentity = new ClaimsIdentity(
                        claims,
                        CookieAuthenticationDefaults.AuthenticationScheme);

                    var principal = new ClaimsPrincipal(claimsIdentity);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        principal,
                        new AuthenticationProperties
                        {
                            IsPersistent = Input.RememberMe,
                            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
                        });

                    _logger.LogInformation("User {Email} logged in successfully.", Input.Email);

                    return LocalRedirect(returnUrl);
                }

                ModelState.AddModelError(string.Empty, "❌ Invalid login attempt (token missing).");
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login API call failed.");
                ModelState.AddModelError(string.Empty, "⚠️ Cannot connect to authentication server.");
                return Page();
            }
        }

        public class LoginResponse
        {
            public string Token { get; set; }
            public DateTime Expiration { get; set; }
            public string Email { get; set; }
        }
    }
}
