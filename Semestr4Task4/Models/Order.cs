namespace Semestr4Task4.Models;

public class Order
{
    public const string TypePurchase = "Purchase";
    public const string TypeRent = "Rent";

    public const string StatusActive = "Active";
    public const string StatusCompleted = "Completed";
    public const string StatusExpired = "Expired";
    public const string StatusReturned = "Returned";

    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int BookId { get; set; }
    public Book? Book { get; set; }
    public string Type { get; set; } = TypePurchase;
    public int RentDays { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string Status { get; set; } = StatusActive;
    public decimal TotalPrice { get; set; }
}
