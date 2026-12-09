namespace Semestr4Task3.Models;

public class Comment
{
    public int Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string AuthorId { get; set; } = string.Empty;

    public ApplicationUser? Author { get; set; }

    public int PostId { get; set; }

    public Post? Post { get; set; }
}
