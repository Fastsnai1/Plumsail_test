using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;
using Semestr4Task3.Models;

namespace Semestr4Task3.Pages.Feed;

[Authorize]
public class IndexModel : PageModel
{
    private readonly BlogDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(BlogDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public IList<Post> Posts { get; set; } = new List<Post>();

    public int SubscribedCount { get; set; }

    public async Task OnGetAsync()
    {
        var current = await _userManager.GetUserAsync(User);
        if (current is null)
        {
            return;
        }

        var followedIds = await _db.Subscriptions
            .Where(s => s.FollowerId == current.Id)
            .Select(s => s.FollowedId)
            .ToListAsync();

        SubscribedCount = followedIds.Count;

        Posts = await _db.Posts
            .Where(p => p.IsPublic && followedIds.Contains(p.AuthorId))
            .Include(p => p.Author)
            .Include(p => p.Tags)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }
}
