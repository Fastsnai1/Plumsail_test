using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;
using Semestr4Task3.Models;

namespace Semestr4Task3.Pages.Profile;

public class IndexModel : PageModel
{
    private readonly BlogDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(BlogDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public ApplicationUser ProfileUser { get; set; } = default!;

    public bool IsOwnProfile { get; set; }

    public List<Post> Posts { get; set; } = new();

    public List<ApplicationUser> Following { get; set; } = new();

    public List<ApplicationUser> Followers { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(string? userName)
    {
        ApplicationUser? user;

        if (string.IsNullOrEmpty(userName))
        {
            user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return RedirectToPage("/Account/Login");
            }

            IsOwnProfile = true;
        }
        else
        {
            user = await _userManager.FindByNameAsync(userName);
            if (user is null)
            {
                return NotFound();
            }

            var current = await _userManager.GetUserAsync(User);
            IsOwnProfile = current is not null && current.Id == user.Id;
        }

        ProfileUser = user;

        var postsQuery = _db.Posts
            .Where(p => p.AuthorId == user.Id);

        if (!IsOwnProfile)
        {
            postsQuery = postsQuery.Where(p => p.IsPublic);
        }

        Posts = await postsQuery
            .Include(p => p.Tags)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();

        Following = await _db.Subscriptions
            .Where(s => s.FollowerId == user.Id)
            .Select(s => s.Followed!)
            .OrderBy(u => u.DisplayName)
            .ToListAsync();

        Followers = await _db.Subscriptions
            .Where(s => s.FollowedId == user.Id)
            .Select(s => s.Follower!)
            .OrderBy(u => u.DisplayName)
            .ToListAsync();

        return Page();
    }
}
