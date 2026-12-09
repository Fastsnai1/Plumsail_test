using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Semestr4Task4.Data;
using Semestr4Task4.Models;
using System.Security.Claims;

namespace Semestr4Task4.Pages.Books;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;

    public DetailsModel(AppDbContext db)
    {
        _db = db;
    }

    public Book? Book { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Book = await _db.Books.FindAsync(id);
        if (Book == null)
        {
            return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostBuyAsync(int id)
    {
        return await CreateOrderAsync(id, Order.TypePurchase, 0);
    }

    public async Task<IActionResult> OnPostRentAsync(int id, int days)
    {
        if (days != 14 && days != 30 && days != 90)
        {
            TempData["Error"] = "Некорректный срок аренды. Доступны: 2 недели, месяц, 3 месяца.";
            return RedirectToPage(new { id });
        }

        return await CreateOrderAsync(id, Order.TypeRent, days);
    }

    private async Task<IActionResult> CreateOrderAsync(int id, string type, int days)
    {
        Book? book = await _db.Books.FindAsync(id);
        if (book == null)
        {
            return NotFound();
        }

        if (User.Identity?.IsAuthenticated != true)
        {
            return Redirect($"/Account/Login?returnUrl=/Books/Details/{id}");
        }

        if (book.Status != "Active" || book.AvailableCount <= 0)
        {
            TempData["Error"] = "Книга сейчас недоступна для покупки или аренды.";
            return RedirectToPage(new { id });
        }

        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        decimal price = type == Order.TypePurchase
            ? book.Price
            : book.Price * days / 100;

        var order = new Order
        {
            UserId = userId,
            BookId = book.Id,
            Type = type,
            RentDays = days,
            StartDate = DateTime.Now,
            EndDate = type == Order.TypeRent ? DateTime.Now.AddDays(days) : null,
            Status = type == Order.TypePurchase ? Order.StatusCompleted : Order.StatusActive,
            TotalPrice = price
        };

        book.AvailableCount--;
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        TempData["Message"] = type == Order.TypePurchase
            ? $"Книга «{book.Title}» куплена за {price:N0} ₽."
            : $"Книга «{book.Title}» арендована на {days} дней за {price:N0} ₽.";

        return RedirectToPage(new { id });
    }
}
