using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task4.Data;
using Semestr4Task4.Models;

namespace Semestr4Task4.Pages.Admin;

[Authorize(Roles = "Admin")]
public class OrdersModel : PageModel
{
    private readonly AppDbContext _db;

    public OrdersModel(AppDbContext db)
    {
        _db = db;
    }

    public List<Order> Orders { get; set; } = new();

    public async Task OnGetAsync()
    {
        Orders = await _db.Orders
            .Include(o => o.User)
            .Include(o => o.Book)
            .OrderByDescending(o => o.StartDate)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostReturnAsync(int id)
    {
        Order? order = await _db.Orders
            .Include(o => o.Book)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
        {
            return RedirectToPage();
        }

        if (order.Type == Order.TypeRent && order.Status == Order.StatusActive)
        {
            order.Status = Order.StatusReturned;
            if (order.Book != null)
            {
                order.Book.AvailableCount++;
            }

            await _db.SaveChangesAsync();
            TempData["Message"] = "Аренда завершена, экземпляр возвращён в наличие.";
        }

        return RedirectToPage();
    }
}
