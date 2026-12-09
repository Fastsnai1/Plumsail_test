namespace Semestr4Task5.Models;

public class AppUser
{
    public int Id { get; set; }
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<Trip> Trips { get; set; } = new();
}
