using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task5.Data;
using Semestr4Task5.Models;

namespace Semestr4Task5.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public int UserCount { get; set; }
    public int TripCount { get; set; }
    public List<Trip> LatestTrips { get; set; } = new();

    public async Task OnGetAsync()
    {
        UserCount = await _db.Users.CountAsync();
        TripCount = await _db.Trips.CountAsync();
        LatestTrips = await _db.Trips
            .Include(t => t.User)
            .OrderByDescending(t => t.CreatedAt)
            .Take(3)
            .ToListAsync();
    }
}
