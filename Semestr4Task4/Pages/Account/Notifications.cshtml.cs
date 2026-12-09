using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task4.Data;
using Semestr4Task4.Models;
using System.Security.Claims;

namespace Semestr4Task4.Pages.Account;

[Authorize]
public class NotificationsModel : PageModel
{
    private readonly AppDbContext _db;

    public NotificationsModel(AppDbContext db)
    {
        _db = db;
    }

    public List<Notification> Items { get; set; } = new();

    public int UnreadCount => Items.Count(n => !n.IsRead);

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task OnGetAsync()
    {
        Items = await _db.Notifications
            .Where(n => n.UserId == UserId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostMarkReadAsync(int id)
    {
        Notification? notification = await _db.Notifications
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == UserId);

        if (notification != null)
        {
            notification.IsRead = true;
            await _db.SaveChangesAsync();
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostMarkAllAsync()
    {
        List<Notification> unread = await _db.Notifications
            .Where(n => n.UserId == UserId && !n.IsRead)
            .ToListAsync();

        foreach (Notification notification in unread)
        {
            notification.IsRead = true;
        }

        await _db.SaveChangesAsync();
        return RedirectToPage();
    }
}
