using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;

namespace Semestr4Task3.Pages.Tags;

public class IndexModel : PageModel
{
    private readonly BlogDbContext _db;

    public IndexModel(BlogDbContext db)
    {
        _db = db;
    }

    public class TagItem
    {
        public string Name { get; set; } = string.Empty;

        public int PostCount { get; set; }
    }

    public List<TagItem> Tags { get; set; } = new();

    public async Task OnGetAsync()
    {
        Tags = await _db.Posts
            .Where(p => p.IsPublic)
            .SelectMany(p => p.Tags)
            .GroupBy(t => t.Name)
            .Select(g => new TagItem
            {
                Name = g.Key,
                PostCount = g.Count(),
            })
            .OrderBy(t => t.Name)
            .ToListAsync();
    }
}
