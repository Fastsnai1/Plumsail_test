namespace Semestr4Task5.Models;

public class Trip
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public required string Country { get; set; }
    public required string City { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public decimal Cost { get; set; }
    public string Currency { get; set; } = "RUB";
    public int RatingTransport { get; set; } = 3;
    public int RatingSafety { get; set; } = 3;
    public int RatingCrowd { get; set; } = 3;
    public int RatingNature { get; set; } = 3;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public int UserId { get; set; }
    public AppUser? User { get; set; }

    public double AverageRating =>
        (RatingTransport + RatingSafety + RatingCrowd + RatingNature) / 4.0;
}
