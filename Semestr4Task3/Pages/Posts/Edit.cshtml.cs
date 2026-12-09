using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;
using Semestr4Task3.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace Semestr4Task3.Pages.Posts;

[Authorize]
public class EditModel : PageModel
{
    private readonly BlogDbContext _db;

    public EditModel(BlogDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public int PostId { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Введите заголовок")]
        [Display(Name = "Заголовок")]
        [StringLength(200, MinimumLength = 3,
            ErrorMessage = "Заголовок должен содержать от 3 до 200 символов")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите текст поста")]
        [Display(Name = "Текст поста")]
        [StringLength(20000,
            ErrorMessage = "Текст не может быть длиннее 20000 символов")]
        public string Content { get; set; } = string.Empty;

        [Display(Name = "Публичный пост (виден всем в ленте)")]
        public bool IsPublic { get; set; }

        [Display(Name = "Теги (через запятую)")]
        [StringLength(500,
            ErrorMessage = "Суммарная длина тегов не может превышать 500 символов")]
        public string Tags { get; set; } = string.Empty;
    }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    private async Task<Post?> FindOwnPostAsync(int id)
    {
        var post = await _db.Posts
            .Include(p => p.Tags)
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

        PostId = post.Id;
        Input = new InputModel
        {
            Title = post.Title,
            Content = post.Content,
            IsPublic = post.IsPublic,
            Tags = string.Join(", ", post.Tags.Select(t => t.Name)),
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var post = await FindOwnPostAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            PostId = post.Id;
            return Page();
        }

        post.Title = Input.Title;
        post.Content = Input.Content;
        post.IsPublic = Input.IsPublic;
        post.UpdatedAt = DateTime.UtcNow;

        if (!post.IsPublic && string.IsNullOrEmpty(post.SecretToken))
        {
            post.SecretToken = Guid.NewGuid().ToString("N");
        }

        post.Tags.Clear();
        foreach (var name in Tag.ParseNames(Input.Tags))
        {
            var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Name == name);
            if (tag is null)
            {
                tag = new Tag { Name = name };
                _db.Tags.Add(tag);
            }

            post.Tags.Add(tag);
        }

        await _db.SaveChangesAsync();

        return RedirectToPage("/Posts/Details", new { id = post.Id });
    }
}
