using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;
using Semestr4Task3.Models;

namespace Semestr4Task3.Pages;

public class IndexModel : PageModel
{
    private readonly BlogDbContext _db;

    public IndexModel(BlogDbContext db)
    {
        _db = db;
    }

    public IList<Post> Posts { get; set; } = new List<Post>();

    public async Task OnGetAsync()
    {
        Posts = await _db.Posts
            .Where(p => p.IsPublic)
            .Include(p => p.Author)
            .Include(p => p.Tags)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}
