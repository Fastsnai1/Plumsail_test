namespace Semestr4Task3.Models;

public class CommentSectionViewModel
{
    public required Post Post { get; set; }

    public bool CanComment { get; set; }

    public string? CurrentUserId { get; set; }

    public bool CanDelete(Comment comment)
    {
        if (CurrentUserId is null)
        {
            return false;
        }

        return comment.AuthorId == CurrentUserId || Post.AuthorId == CurrentUserId;
    }
}
