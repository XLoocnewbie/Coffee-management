using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Coffee_management.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly ILogger<RegisterModel> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public RegisterModel(ILogger<RegisterModel> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            public string FullName { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Required]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Passwords do not match.")]
            public string ConfirmPassword { get; set; }

            [Required]
            [Phone]
            public string PhoneNumber { get; set; }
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
                client.BaseAddress = new Uri("https://localhost:7074");


                var registerRequest = new
                {
                    FullName = string.IsNullOrWhiteSpace(Input.FullName) ? null : Input.FullName.Trim(), // ✅ xử lý chuỗi
                    Email = Input.Email?.Trim(),
                    Password = Input.Password,
                    PhoneNumber = Input.PhoneNumber
                };

                var content = new StringContent(
                    JsonSerializer.Serialize(registerRequest),
                    Encoding.UTF8,
                    "application/json");

                var response = await client.PostAsync("/api/auth/register", content);

                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation("User registered successfully.");
                    return LocalRedirect(returnUrl); // 👉 Redirect đúng flow
                }
                else
                {
                    var errorDetail = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError(string.Empty, $"Register failed: {errorDetail}");
                    return Page();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Register API call failed.");
                ModelState.AddModelError(string.Empty, "Cannot connect to server.");
                return Page();
            }
        }
    }
}
