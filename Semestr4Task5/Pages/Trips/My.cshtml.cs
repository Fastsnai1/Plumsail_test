using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task5.Data;
using Semestr4Task5.Models;
using Semestr4Task5.Services;

namespace Semestr4Task5.Pages.Trips;

[Authorize]
public class MyModel : PageModel
{
    private readonly AppDbContext _db;

    public MyModel(AppDbContext db) => _db = db;

    public List<Trip> Trips { get; set; } = new();

    public async Task OnGetAsync()
    {
        var userId = User.GetUserId()!.Value;
        Trips = await _db.Trips
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = User.GetUserId()!.Value;
        var trip = await _db.Trips
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (trip is not null)
        {
            _db.Trips.Remove(trip);
            await _db.SaveChangesAsync();
            TempData["Message"] = "Путешествие удалено.";
        }

        return RedirectToPage();
    }
}
