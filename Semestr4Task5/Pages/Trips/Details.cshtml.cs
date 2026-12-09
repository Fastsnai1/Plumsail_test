using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task5.Data;
using Semestr4Task5.Models;

namespace Semestr4Task5.Pages.Trips;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _db;

    public DetailsModel(AppDbContext db) => _db = db;

    public Trip? Trip { get; set; }

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        Trip = await _db.Trips
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (Trip is null)
        {
            return NotFound();
        }

        return Page();
    }
}
