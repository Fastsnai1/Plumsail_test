namespace Semestr4Task4.Models;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int Year { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = "Active";
    public int AvailableCount { get; set; }
    public string Description { get; set; } = string.Empty;
}
