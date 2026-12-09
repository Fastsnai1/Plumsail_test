using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;
using Semestr4Task3.Models;
using System.Security.Claims;

namespace Semestr4Task3.Pages.Posts;

public class DetailsModel : PageModel
{
    private readonly BlogDbContext _db;

    public DetailsModel(BlogDbContext db)
    {
        _db = db;
    }

    public Post Post { get; set; } = default!;

    public bool IsAuthor { get; set; }

    [BindProperty]
    public string? NewComment { get; set; }

    public CommentSectionViewModel CommentsSection => new()
    {
        Post = Post,
        CanComment = User.Identity?.IsAuthenticated == true,
        CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
    };

    private async Task<Post?> LoadVisiblePostAsync(int id)
    {
        var post = await _db.Posts
            .Include(p => p.Author)
            .Include(p => p.Tags)
            .Include(p => p.Comments).ThenInclude(c => c.Author)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (post is null)
        {
            return null;
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        IsAuthor = post.AuthorId == userId;

        if (!post.IsPublic && !IsAuthor)
        {
            return null;
        }

        return post;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var post = await LoadVisiblePostAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        Post = post;
        return Page();
    }

    public async Task<IActionResult> OnPostAddCommentAsync(int id)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToPage("/Account/Login",
                new { returnUrl = $"/Posts/Details/{id}" });
        }

        var post = await LoadVisiblePostAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        Post = post;

        if (string.IsNullOrWhiteSpace(NewComment))
        {
            ModelState.AddModelError(nameof(NewComment), "Введите текст комментария");
            return Page();
        }

        if (NewComment.Length > 2000)
        {
            ModelState.AddModelError(nameof(NewComment),
                "Комментарий не может быть длиннее 2000 символов");
            return Page();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        _db.Comments.Add(new Comment
        {
            Content = NewComment.Trim(),
            AuthorId = userId,
            PostId = post.Id,
        });
        await _db.SaveChangesAsync();

        return RedirectToPage("/Posts/Details", new { id });
    }
}
