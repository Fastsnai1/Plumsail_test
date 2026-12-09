using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task5.Data;
using Semestr4Task5.Models;

namespace Semestr4Task5.Pages.Trips;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db) => _db = db;

    public List<Trip> Trips { get; set; } = new();

    public async Task OnGetAsync()
    {
        Trips = await _db.Trips
            .Include(t => t.User)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }
}
