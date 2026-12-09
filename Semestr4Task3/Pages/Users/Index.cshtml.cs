using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Data;
using Semestr4Task3.Models;

namespace Semestr4Task3.Pages.Users;

public class IndexModel : PageModel
{
    private readonly BlogDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(BlogDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public class UserListItem
    {
        public string UserName { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public bool IsSubscribed { get; set; }
    }

    public List<UserListItem> Users { get; set; } = new();

    public bool IsAuthenticated => User.Identity?.IsAuthenticated == true;

    public async Task OnGetAsync()
    {
        await LoadAsync();
    }

    public async Task<IActionResult> OnPostSubscribeAsync(string userName)
    {
        return await ChangeSubscriptionAsync(userName, subscribe: true);
    }

    public async Task<IActionResult> OnPostUnsubscribeAsync(string userName)
    {
        return await ChangeSubscriptionAsync(userName, subscribe: false);
    }

    private async Task LoadAsync()
    {
        var current = await _userManager.GetUserAsync(User);
        var currentId = current?.Id;

        var users = await _userManager.Users
            .Where(u => u.Id != currentId)
            .OrderBy(u => u.DisplayName)
            .ToListAsync();

        var subscribedIds = currentId is null
            ? new List<string>()
            : await _db.Subscriptions
                .Where(s => s.FollowerId == currentId)
                .Select(s => s.FollowedId)
                .ToListAsync();

        Users = users.Select(u => new UserListItem
        {
            UserName = u.UserName ?? string.Empty,
            DisplayName = u.DisplayName,
            IsSubscribed = subscribedIds.Contains(u.Id),
        }).ToList();
    }

    private async Task<IActionResult> ChangeSubscriptionAsync(string userName, bool subscribe)
    {
        var current = await _userManager.GetUserAsync(User);
        if (current is null || string.IsNullOrEmpty(userName))
        {
            return RedirectToPage();
        }

        var target = await _userManager.FindByNameAsync(userName);
        if (target is null || target.Id == current.Id)
        {
            return RedirectToPage();
        }

        var existing = await _db.Subscriptions
            .FirstOrDefaultAsync(s => s.FollowerId == current.Id && s.FollowedId == target.Id);

        if (subscribe && existing is null)
        {
            _db.Subscriptions.Add(new Subscription
            {
                FollowerId = current.Id,
                FollowedId = target.Id,
            });
            await _db.SaveChangesAsync();
        }
        else if (!subscribe && existing is not null)
        {
            _db.Subscriptions.Remove(existing);
            await _db.SaveChangesAsync();
        }

        return RedirectToPage();
    }
}
