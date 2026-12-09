using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;
using Semestr4Task3.Models;

namespace Semestr4Task3.Pages.Tags;

public class DetailsModel : PageModel
{
    private readonly BlogDbContext _db;

    public DetailsModel(BlogDbContext db)
    {
        _db = db;
    }

    public string TagName { get; set; } = string.Empty;

    public string Sort { get; set; } = "date-desc";

    public IList<Post> Posts { get; set; } = new List<Post>();

    public async Task<IActionResult> OnGetAsync(string name, string? sort)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return NotFound();
        }

        TagName = name.Trim().ToLowerInvariant();
        Sort = sort switch
        {
            "date-asc" or "title" => sort,
            _ => "date-desc",
        };

        var query = _db.Posts
            .Where(p => p.IsPublic && p.Tags.Any(t => t.Name == TagName));

        Posts = Sort switch
        {
            "date-asc" => await query
                .Include(p => p.Author)
                .Include(p => p.Tags)
                .OrderBy(p => p.CreatedAt)
                .ToListAsync(),
            "title" => await query
                .Include(p => p.Author)
                .Include(p => p.Tags)
                .OrderBy(p => p.Title)
                .ToListAsync(),
            _ => await query
                .Include(p => p.Author)
                .Include(p => p.Tags)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync(),
        };

        return Page();
    }
}
