namespace Semestr4Task3.Models;

public class Subscription
{
    public int Id { get; set; }

    public string FollowerId { get; set; } = string.Empty;

    public ApplicationUser? Follower { get; set; }

    public string FollowedId { get; set; } = string.Empty;

    public ApplicationUser? Followed { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
