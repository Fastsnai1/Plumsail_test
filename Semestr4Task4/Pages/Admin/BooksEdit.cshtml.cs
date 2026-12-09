using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Semestr4Task4.Data;
using Semestr4Task4.Models;

namespace Semestr4Task4.Pages.Admin;

[Authorize(Roles = "Admin")]
public class BooksEditModel : PageModel
{
    private readonly AppDbContext _db;

    public BooksEditModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Book Book { get; set; } = new();

    public bool IsEdit => Book.Id != 0;

    public string? ErrorMessage { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id.HasValue)
        {
            Book? existing = await _db.Books.FindAsync(id.Value);
            if (existing == null)
            {
                return RedirectToPage("/Admin/Books");
            }

            Book = existing;
        }
        else
        {
            Book = new Book
            {
                Status = "Active",
                AvailableCount = 1,
                Year = DateTime.Now.Year
            };
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Book.Title))
        {
            ErrorMessage = "Укажите название книги.";
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Book.Author))
        {
            ErrorMessage = "Укажите автора.";
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Book.Category))
        {
            ErrorMessage = "Укажите категорию.";
            return Page();
        }

        if (Book.Year < 1400 || Book.Year > 2100)
        {
            ErrorMessage = "Год написания должен быть в диапазоне 1400–2100.";
            return Page();
        }

        if (Book.Price < 0)
        {
            ErrorMessage = "Цена не может быть отрицательной.";
            return Page();
        }

        if (Book.AvailableCount < 0)
        {
            ErrorMessage = "Количество экземпляров не может быть отрицательным.";
            return Page();
        }

        if (Book.Status != "Active" && Book.Status != "Disabled")
        {
            ErrorMessage = "Некорректный статус.";
            return Page();
        }

        if (Book.Id == 0)
        {
            _db.Books.Add(Book);
            TempData["Message"] = $"Книга «{Book.Title}» добавлена.";
        }
        else
        {
            Book? existing = await _db.Books.FindAsync(Book.Id);
            if (existing == null)
            {
                return RedirectToPage("/Admin/Books");
            }

            existing.Title = Book.Title;
            existing.Author = Book.Author;
            existing.Category = Book.Category;
            existing.Year = Book.Year;
            existing.Price = Book.Price;
            existing.Status = Book.Status;
            existing.AvailableCount = Book.AvailableCount;
            existing.Description = Book.Description;
            TempData["Message"] = $"Книга «{Book.Title}» обновлена.";
        }

        await _db.SaveChangesAsync();
        return RedirectToPage("/Admin/Books");
    }
}
