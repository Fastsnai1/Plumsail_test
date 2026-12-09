using Microsoft.EntityFrameworkCore;
using Semestr4Task4.Data;
using Semestr4Task4.Models;

namespace Semestr4Task4.Services;

public class RentalReminderService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(30);
    private static readonly TimeSpan WarningWindow = TimeSpan.FromDays(3);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RentalReminderService> _logger;

    public RentalReminderService(
        IServiceScopeFactory scopeFactory,
        ILogger<RentalReminderService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Сервис напоминаний об аренде запущен (проверка каждые {Interval}s, окно предупреждения: {Days} дн.)",
            Interval.TotalSeconds, WarningWindow.Days);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при проверке сроков аренды");
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    public async Task RunOnceAsync(CancellationToken cancellationToken = default)
    {
        using IServiceScope scope = _scopeFactory.CreateScope();
        AppDbContext db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        DateTime now = DateTime.Now;
        bool changed = false;

        List<Order> expired = await db.Orders
            .Include(o => o.Book)
            .Where(o => o.Type == Order.TypeRent
                && o.Status == Order.StatusActive
                && o.EndDate <= now)
            .ToListAsync(cancellationToken);

        foreach (Order order in expired)
        {
            order.Status = Order.StatusExpired;
            if (order.Book != null)
            {
                order.Book.AvailableCount++;
            }

            bool exists = await db.Notifications.AnyAsync(
                n => n.OrderId == order.Id && n.Kind == Notification.KindExpired,
                cancellationToken);

            if (!exists)
            {
                db.Notifications.Add(new Notification
                {
                    UserId = order.UserId,
                    OrderId = order.Id,
                    Kind = Notification.KindExpired,
                    Message = $"Аренда книги «{order.Book?.Title ?? "неизвестная"}» истекла {order.EndDate:dd.MM.yyyy}. Экземпляр возвращён в наличие.",
                    CreatedAt = now
                });
            }

            changed = true;
        }

        List<Order> expiring = await db.Orders
            .Include(o => o.Book)
            .Where(o => o.Type == Order.TypeRent
                && o.Status == Order.StatusActive
                && o.EndDate > now
                && o.EndDate <= now.Add(WarningWindow))
            .ToListAsync(cancellationToken);

        foreach (Order order in expiring)
        {
            bool exists = await db.Notifications.AnyAsync(
                n => n.OrderId == order.Id && n.Kind == Notification.KindExpiring,
                cancellationToken);

            if (!exists)
            {
                db.Notifications.Add(new Notification
                {
                    UserId = order.UserId,
                    OrderId = order.Id,
                    Kind = Notification.KindExpiring,
                    Message = $"Аренда книги «{order.Book?.Title ?? "неизвестная"}» заканчивается {order.EndDate:dd.MM.yyyy}. Не забудьте вернуть книгу.",
                    CreatedAt = now
                });
                changed = true;
            }
        }

        if (changed)
        {
            await db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Обработаны аренды: истекло {Expired}, предупреждений отправлено {Expiring}",
                expired.Count, expiring.Count);
        }
    }
}
