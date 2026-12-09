using Semestr4Task5.Models;
using Semestr4Task5.Services;

namespace Semestr4Task5.Data;

public static class SeedData
{
    public static void Run(AppDbContext db)
    {
        if (db.Users.Any())
        {
            return;
        }

        var ivan = new AppUser
        {
            UserName = "ivan",
            Email = "ivan@example.com",
            PasswordHash = PasswordHasher.Hash("12345"),
        };

        var petr = new AppUser
        {
            UserName = "petr",
            Email = "petr@example.com",
            PasswordHash = PasswordHasher.Hash("12345"),
        };

        var trips = new List<Trip>
        {
            new()
            {
                Title = "Отпуск в Сочи",
                Description = "Море, горы и прогулки по набережной. Жильё арендовали в центре, ездили на кабинке в Красную Поляну.",
                Country = "Россия",
                City = "Сочи",
                Latitude = 45.0355,
                Longitude = 38.9753,
                Cost = 45000m,
                Currency = "RUB",
                RatingTransport = 4,
                RatingSafety = 4,
                RatingCrowd = 3,
                RatingNature = 5,
                StartDate = new DateOnly(2025, 7, 1),
                EndDate = new DateOnly(2025, 7, 10),
                User = ivan,
            },
            new()
            {
                Title = "Экскурсия по Санкт-Петербургу",
                Description = "Пять дней по достопримечательностям: Эрмитаж, Петропавловская крепость, развод мостов.",
                Country = "Россия",
                City = "Санкт-Петербург",
                Latitude = 59.9391,
                Longitude = 30.3159,
                Cost = 25000m,
                Currency = "RUB",
                RatingTransport = 4,
                RatingSafety = 3,
                RatingCrowd = 5,
                RatingNature = 2,
                StartDate = new DateOnly(2025, 5, 15),
                EndDate = new DateOnly(2025, 5, 19),
                User = ivan,
            },
            new()
            {
                Title = "Путешествие в Казань",
                Description = "Выходные в Казани: Казанский кремль, Старо-Татарская слобода, плотина и Булак.",
                Country = "Россия",
                City = "Казань",
                Latitude = 55.7963,
                Longitude = 49.1064,
                Cost = 15000m,
                Currency = "RUB",
                RatingTransport = 3,
                RatingSafety = 4,
                RatingCrowd = 4,
                RatingNature = 3,
                StartDate = new DateOnly(2025, 8, 10),
                EndDate = new DateOnly(2025, 8, 14),
                User = petr,
            },
            new()
            {
                Title = "Поход в горы Кавказа",
                Description = "Недельный маршрут у Кисловодска: озеро Гоцелин, озеро Сылтан, ночёвки в палатках.",
                Country = "Россия",
                City = "Кисловодск",
                Latitude = 43.9057,
                Longitude = 42.7167,
                Cost = 12000m,
                Currency = "RUB",
                RatingTransport = 2,
                RatingSafety = 2,
                RatingCrowd = 1,
                RatingNature = 5,
                StartDate = new DateOnly(2025, 9, 1),
                EndDate = new DateOnly(2025, 9, 7),
                User = petr,
            },
        };

        db.AddRange(trips);
        db.SaveChanges();
    }
}
