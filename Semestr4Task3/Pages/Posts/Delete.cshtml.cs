using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;
using Semestr4Task3.Models;
using System.Security.Claims;

namespace Semestr4Task3.Pages.Posts;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly BlogDbContext _db;

    public DeleteModel(BlogDbContext db)
    {
        _db = db;
    }

    public Post Post { get; set; } = default!;

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private async Task<Post?> FindOwnPostAsync(int id)
    {
        var post = await _db.Posts
            .Include(p => p.Author)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post is null || post.AuthorId != CurrentUserId)
        {
            return null;
        }

        return post;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var post = await FindOwnPostAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        Post = post;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var post = await FindOwnPostAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        _db.Posts.Remove(post);
        await _db.SaveChangesAsync();

        return RedirectToPage("/Index");
    }
}
