using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Coffee_management.Areas.Identity.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnPost(string returnUrl = null)
        {
            HttpContext.Session.Clear(); // clear token + roles
            returnUrl ??= Url.Content("~/");
            return LocalRedirect(returnUrl);
        }
    }
}
