using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task4.Data;
using Semestr4Task4.Models;

namespace Semestr4Task4.Pages.Admin;

[Authorize(Roles = "Admin")]
public class BooksModel : PageModel
{
    private readonly AppDbContext _db;

    public BooksModel(AppDbContext db)
    {
        _db = db;
    }

    public List<Book> Books { get; set; } = new();

    public async Task OnGetAsync()
    {
        Books = await _db.Books.OrderBy(b => b.Title).ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        Book? book = await _db.Books.FindAsync(id);
        if (book == null)
        {
            return RedirectToPage();
        }

        if (await _db.Orders.AnyAsync(o => o.BookId == id))
        {
            TempData["Error"] = "Нельзя удалить книгу, на которую есть заказы. Снимите её с продажи (статус «Снят с продажи»).";
            return RedirectToPage();
        }

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        TempData["Message"] = $"Книга «{book.Title}» удалена.";
        return RedirectToPage();
    }
}
