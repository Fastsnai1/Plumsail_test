using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Semestr4Task3.Models;

namespace Semestr4Task3.Data;

public static class DbSeeder
{
    public const string DemoPassword = "Password123!";

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var db = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (await db.Posts.AnyAsync())
        {
            return;
        }

        var users = await CreateUsersAsync(userManager);

        var tags = CreateTags();
        db.Tags.AddRange(tags.Values);

        var posts = CreatePosts(users, tags);
        db.Posts.AddRange(posts);

        CreateSubscriptions(db, users);

        db.Comments.AddRange(CreateComments(users, posts));

        await db.SaveChangesAsync();

        Console.WriteLine(
            $"[Seed] База данных заполнена демо-данными: "
            + $"{users.Count} пользователей, {posts.Count} постов, "
            + $"{tags.Count} тегов, {db.Subscriptions.Count()} подписок, "
            + $"{db.Comments.Count()} комментариев.");
    }

    private static async Task<Dictionary<string, ApplicationUser>> CreateUsersAsync(
        UserManager<ApplicationUser> userManager)
    {
        var seedUsers = new (string UserName, string Email, string DisplayName)[]
        {
            ("alice", "alice@example.com", "Алиса Смирнова"),
            ("bob", "bob@example.com", "Борис Ковалёв"),
            ("carol", "carol@example.com", "Каролина Дёмина"),
            ("dave", "dave@example.com", "Давид Орлов"),
        };

        var users = new Dictionary<string, ApplicationUser>();

        foreach (var (userName, email, displayName) in seedUsers)
        {
            var user = new ApplicationUser
            {
                UserName = userName,
                Email = email,
                EmailConfirmed = true,
                DisplayName = displayName,
            };

            var result = await userManager.CreateAsync(user, DemoPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException(
                    $"Не удалось создать пользователя {userName}: {errors}");
            }

            users[userName] = user;
        }

        return users;
    }

    private static Dictionary<string, Tag> CreateTags()
    {
        var names = new[] { "новости", "учёба", "технологии", "личное", "книги" };

        return names.ToDictionary(
            name => name,
            name => new Tag { Name = name });
    }

    private static List<Post> CreatePosts(
        Dictionary<string, ApplicationUser> users,
        Dictionary<string, Tag> tags)
    {
        return new List<Post>
        {
            new Post
            {
                Title = "Добро пожаловать в наш блог!",
                Content = "Привет! Это наш учебный блог. Здесь мы будем публиковать посты, "
                    + "делиться тегами и комментировать друг друга. Добро пожаловать!",
                IsPublic = true,
                Author = users["alice"],
                CreatedAt = DateTime.UtcNow.AddDays(-14),
                Tags = { tags["новости"], tags["учёба"] },
            },
            new Post
            {
                Title = "Как я изучал ASP.NET Core",
                Content = "За последние недели я разбирался с Razor Pages, EF Core и Identity. "
                    + "Самое сложное — понять порядок middleware и как работает привязка моделей. "
                    + "Советую начинать с маленьких страниц и постепенно усложнять.",
                IsPublic = true,
                Author = users["alice"],
                CreatedAt = DateTime.UtcNow.AddDays(-10),
                Tags = { tags["учёба"], tags["технологии"] },
            },
            new Post
            {
                Title = "Мой первый пост",
                Content = "Наконец-то завёл блог. Напишу пока немного о себе: учусь, кодю "
                    + "и иногда гуляю. Дальше будут посты поинтереснее.",
                IsPublic = true,
                Author = users["bob"],
                CreatedAt = DateTime.UtcNow.AddDays(-7),
                Tags = { tags["личное"] },
            },
            new Post
            {
                Title = "Секретный план на каникулы",
                Content = "Этот пост скрыт от общих лент: здесь мой настоящий план на каникулы — "
                    + "две книги, курс по базам данных и поездка к бабушке. "
                    + "Открыть его можно только по секретной ссылке.",
                IsPublic = false,
                SecretToken = "demo-secret-link-token",
                Author = users["bob"],
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                Tags = { tags["личное"] },
            },
            new Post
            {
                Title = "Топ-5 книг этого семестра",
                Content = "1. «Чистый код»; 2. «Паттерны проектирования»; "
                    + "3. «ASP.NET Core в действии»; 4. «Скользящее окно»; "
                    + "5. «Мастер Маргарита» — просто для баланса.",
                IsPublic = true,
                Author = users["carol"],
                CreatedAt = DateTime.UtcNow.AddDays(-4),
                Tags = { tags["книги"] },
            },
            new Post
            {
                Title = "Закулисье нашей группы",
                Content = "Сегодня сдали лабу по дисциплине семестра. "
                    + "Спасибо всем, кто помогал с настройкой окружения — "
                    + "без вас бы ничего не собралось.",
                IsPublic = true,
                Author = users["carol"],
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                Tags = { tags["учёба"], tags["новости"] },
            },
            new Post
            {
                Title = "Рецепт идеального кофе",
                Content = "Зёрна свежей обжарки, вода 92 градуса, помол под турку "
                    + "и терпение. Всё остальное — маркетинг.",
                IsPublic = true,
                Author = users["dave"],
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                Tags = { tags["личное"] },
            },
        };
    }

    private static void CreateSubscriptions(
        BlogDbContext db,
        Dictionary<string, ApplicationUser> users)
    {
        var pairs = new (string Follower, string Followed)[]
        {
            ("alice", "bob"),
            ("alice", "carol"),
            ("bob", "alice"),
            ("bob", "dave"),
            ("carol", "alice"),
            ("carol", "bob"),
            ("dave", "alice"),
            ("dave", "carol"),
        };

        foreach (var (follower, followed) in pairs)
        {
            db.Subscriptions.Add(new Subscription
            {
                FollowerId = users[follower].Id,
                FollowedId = users[followed].Id,
            });
        }
    }

    private static List<Comment> CreateComments(
        Dictionary<string, ApplicationUser> users,
        List<Post> posts)
    {
        return new List<Comment>
        {
            new Comment
            {
                Content = "Отличный старт, жду новые посты!",
                Author = users["bob"],
                Post = posts[0],
                CreatedAt = DateTime.UtcNow.AddDays(-13),
            },
            new Comment
            {
                Content = "Согласна, оформление уже нравится.",
                Author = users["carol"],
                Post = posts[0],
                CreatedAt = DateTime.UtcNow.AddDays(-12),
            },
            new Comment
            {
                Content = "Классно начал! Первый пост — самый сложный.",
                Author = users["alice"],
                Post = posts[2],
                CreatedAt = DateTime.UtcNow.AddDays(-6),
            },
            new Comment
            {
                Content = "Спасибо за список, добавила две книги в закладки.",
                Author = users["dave"],
                Post = posts[4],
                CreatedAt = DateTime.UtcNow.AddDays(-3),
            },
            new Comment
            {
                Content = "Кофе — это святая правда.",
                Author = users["alice"],
                Post = posts[6],
                CreatedAt = DateTime.UtcNow.AddHours(-12),
            },
        };
    }
}
