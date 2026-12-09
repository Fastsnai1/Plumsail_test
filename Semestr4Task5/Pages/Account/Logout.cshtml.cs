using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Semestr4Task5.Services;

namespace Semestr4Task5.Pages.Account;

public class LogoutModel : PageModel
{
    public async Task<IActionResult> OnGetAsync()
    {
        await HttpContext.SignOutUserAsync();
        return RedirectToPage("/Index");
    }
}
