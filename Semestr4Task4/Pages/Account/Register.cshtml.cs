using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task4.Data;
using Semestr4Task4.Models;
using Semestr4Task4.Services;
using System.ComponentModel.DataAnnotations;

namespace Semestr4Task4.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly AppDbContext _db;

    public RegisterModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public string FullName { get; set; } = string.Empty;

    [BindProperty]
    public string Email { get; set; } = string.Empty;

    [BindProperty]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;

    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        string email = Email.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(FullName))
        {
            ErrorMessage = "Укажите имя.";
            return Page();
        }

        if (!Email.Contains('@') || !email.Contains('.'))
        {
            ErrorMessage = "Некорректный email.";
            return Page();
        }

        if (Password.Length < 6)
        {
            ErrorMessage = "Пароль должен содержать не менее 6 символов.";
            return Page();
        }

        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают.";
            return Page();
        }

        if (await _db.Users.AnyAsync(u => u.Email == email))
        {
            ErrorMessage = "Пользователь с таким email уже зарегистрирован.";
            return Page();
        }

        var user = new User
        {
            FullName = FullName.Trim(),
            Email = email,
            PasswordHash = PasswordHasher.Hash(Password),
            Role = "User"
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await SignInHelper.SignInAsync(HttpContext, user);

        return Redirect("/");
    }
}
