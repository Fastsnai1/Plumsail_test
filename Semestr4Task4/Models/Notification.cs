namespace Semestr4Task4.Models;

public class Notification
{
    public const string KindExpiring = "Expiring";
    public const string KindExpired = "Expired";

    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int? OrderId { get; set; }
    public string Kind { get; set; } = KindExpiring;
    public string Message { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
