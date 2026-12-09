using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;
using System.Security.Claims;

namespace Semestr4Task3.Pages.Comments;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly BlogDbContext _db;

    public DeleteModel(BlogDbContext db)
    {
        _db = db;
    }

    public IActionResult OnGet()
    {
        return RedirectToPage("/Index");
    }

    public async Task<IActionResult> OnPostAsync(int id, string? returnUrl)
    {
        var comment = await _db.Comments
            .Include(c => c.Post)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (comment is null)
        {
            return NotFound();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (comment.AuthorId != userId && comment.Post!.AuthorId != userId)
        {
            return NotFound();
        }

        var postId = comment.PostId;
        _db.Comments.Remove(comment);
        await _db.SaveChangesAsync();

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToPage("/Posts/Details", new { id = postId });
    }
}
