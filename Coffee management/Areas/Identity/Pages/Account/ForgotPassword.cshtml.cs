using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace Coffee_management.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly ILogger<ForgotPasswordModel> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public ForgotPasswordModel(ILogger<ForgotPasswordModel> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string StatusMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; }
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


                var request = new { Email = Input.Email };

                var content = new StringContent(
                    JsonSerializer.Serialize(request),
                    Encoding.UTF8,
                    "application/json");

                // Gọi API quên mật khẩu
                var response = await client.PostAsync("/api/auth/forgot-password", content);

                if (response.IsSuccessStatusCode)
                {
                    StatusMessage = "If the email exists, password reset instructions have been sent.";
                    _logger.LogInformation($"Forgot password request sent for {Input.Email}.");
                    return Page(); // ở đây mình không redirect mà chỉ hiển thị thông báo
                }

                ModelState.AddModelError(string.Empty, "Request failed. Please try again.");
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ForgotPassword API call failed.");
                ModelState.AddModelError(string.Empty, "Cannot connect to server.");
                return Page();
            }
        }
    }
}
