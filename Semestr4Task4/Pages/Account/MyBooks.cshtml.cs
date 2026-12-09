using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task4.Data;
using Semestr4Task4.Models;
using System.Security.Claims;

namespace Semestr4Task4.Pages.Account;

[Authorize]
public class MyBooksModel : PageModel
{
    private readonly AppDbContext _db;

    public MyBooksModel(AppDbContext db)
    {
        _db = db;
    }

    public List<Order> Orders { get; set; } = new();

    public async Task OnGetAsync()
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        Orders = await _db.Orders
            .Where(o => o.UserId == userId)
            .Include(o => o.Book)
            .OrderByDescending(o => o.StartDate)
            .ToListAsync();
    }
}
