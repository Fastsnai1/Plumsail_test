using Microsoft.AspNetCore.Identity;

namespace Semestr4Task3.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;

    public ICollection<Post> Posts { get; set; } = new List<Post>();

    public ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public ICollection<Subscription> Following { get; set; } = new List<Subscription>();

    public ICollection<Subscription> Followers { get; set; } = new List<Subscription>();
}
