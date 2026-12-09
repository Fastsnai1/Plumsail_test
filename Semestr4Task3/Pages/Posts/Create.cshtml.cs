using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;
using Semestr4Task3.Models;
using System.ComponentModel.DataAnnotations;

namespace Semestr4Task3.Pages.Posts;

[Authorize]
public class CreateModel : PageModel
{
    private readonly BlogDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public CreateModel(BlogDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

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
        public bool IsPublic { get; set; } = true;

        [Display(Name = "Теги (через запятую)")]
        [StringLength(500,
            ErrorMessage = "Суммарная длина тегов не может превышать 500 символов")]
        public string Tags { get; set; } = string.Empty;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user is null)
        {
            return RedirectToPage("/Account/Login");
        }

        var post = new Post
        {
            Title = Input.Title,
            Content = Input.Content,
            IsPublic = Input.IsPublic,
            AuthorId = user.Id,
            SecretToken = Input.IsPublic ? null : Guid.NewGuid().ToString("N"),
        };

        post.Tags = await ResolveTagsAsync(Input.Tags);

        _db.Posts.Add(post);
        await _db.SaveChangesAsync();

        return RedirectToPage("/Posts/Details", new { id = post.Id });
    }

    private async Task<List<Tag>> ResolveTagsAsync(string rawTags)
    {
        var result = new List<Tag>();

        foreach (var name in Tag.ParseNames(rawTags))
        {
            var tag = await _db.Tags.FirstOrDefaultAsync(t => t.Name == name);
            if (tag is null)
            {
                tag = new Tag { Name = name };
                _db.Tags.Add(tag);
            }

            result.Add(tag);
        }

        return result;
    }
}
