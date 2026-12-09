using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Semestr4Task5.Data;
using Semestr4Task5.Models;
using Semestr4Task5.Services;

namespace Semestr4Task5.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly AppDbContext _db;

    public RegisterModel(AppDbContext db) => _db = db;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Введите имя пользователя")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Имя пользователя: 3–50 символов")]
        public string UserName { get; set; } = "";

        [Required(ErrorMessage = "Введите email")]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Введите пароль")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль: минимум 6 символов")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Повторите пароль")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; } = "";
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (_db.Users.Any(u => u.UserName == Input.UserName))
        {
            ModelState.AddModelError("Input.UserName", "Пользователь с таким именем уже существует");
            return Page();
        }

        var user = new AppUser
        {
            UserName = Input.UserName,
            Email = Input.Email,
            PasswordHash = PasswordHasher.Hash(Input.Password),
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await HttpContext.SignInUserAsync(user);
        return RedirectToPage("/Index");
    }
}
