using Microsoft.EntityFrameworkCore;
using Semestr4Task4.Models;

namespace Semestr4Task4.Data;

public static class DbInitializer
{
    public static void Initialize(AppDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Users.Any())
        {
            return;
        }

        db.Users.AddRange(
            new User
            {
                Email = "admin@shop.local",
                FullName = "Администратор",
                PasswordHash = PasswordHasher.Hash("admin"),
                Role = "Admin"
            },
            new User
            {
                Email = "user@shop.local",
                FullName = "Тестовый пользователь",
                PasswordHash = PasswordHasher.Hash("12345"),
                Role = "User"
            });

        db.Books.AddRange(
            new Book { Title = "Мастер и Маргарита", Author = "Михаил Булгаков", Category = "Классика", Year = 1967, Price = 450, AvailableCount = 5, Description = "Роман о пришествии Воланда в Москву и судьбах людей, столкнувшихся с миром магии." },
            new Book { Title = "Преступление и наказание", Author = "Фёдор Достоевский", Category = "Классика", Year = 1866, Price = 400, AvailableCount = 4, Description = "Психологический роман о бывшем студенте Раскольникове и его теории о людях." },
            new Book { Title = "1984", Author = "Джордж Оруэлл", Category = "Антиутопия", Year = 1949, Price = 350, AvailableCount = 6, Description = "Классическая антиутопия о тоталитарном государстве и тотальной слежке." },
            new Book { Title = "Маленький принц", Author = "Антуан де Сент-Экзюпери", Category = "Философия", Year = 1943, Price = 300, AvailableCount = 7, Description = "Притча о дружбе, любви и ответственности, рассказанная от лица пилота и маленького принца." },
            new Book { Title = "Властелин колец", Author = "Дж. Р. Р. Толкин", Category = "Фэнтези", Year = 1954, Price = 850, AvailableCount = 3, Description = "Эпическая трилогия о Кольце Всевластья и пути его уничтожения." },
            new Book { Title = "Гарри Поттер и философский камень", Author = "Джоан Роулинг", Category = "Фэнтези", Year = 1997, Price = 600, AvailableCount = 5, Description = "Первая книга о юном волшебнике, попавшем в школу чародейства и волшебства." },
            new Book { Title = "Атлас, раздвинувший плечи", Author = "Айн Рэнд", Category = "Роман", Year = 1957, Price = 700, AvailableCount = 2, Description = "Роман о предпринимателях, создающих новую железную дорогу в мире, где талант подавлен." },
            new Book { Title = "Три товарища", Author = "Эрих Мария Ремарк", Category = "Роман", Year = 1936, Price = 500, AvailableCount = 4, Description = "История дружбы и любви в Германии 1920-х годов." },
            new Book { Title = "Дюна", Author = "Фрэнк Герберт", Category = "Научная фантастика", Year = 1965, Price = 750, AvailableCount = 3, Description = "Политическая фантастика о пустынной планете Арракис и борьбе за специю меланж." },
            new Book { Title = "Солярис", Author = "Станислав Лем", Category = "Научная фантастика", Year = 1961, Price = 420, AvailableCount = 5, Description = "Философский роман о контакте с разумным океаном планеты Солярис." },
            new Book { Title = "451 градус по Фаренгейту", Author = "Рэй Брэдбери", Category = "Антиутопия", Year = 1953, Price = 380, AvailableCount = 4, Description = "Антиутопия о мире, где книги запрещены и сжигаются пожарными." },
            new Book { Title = "12 стульев", Author = "Ильф и Петров", Category = "Сатира", Year = 1928, Price = 330, AvailableCount = 6, Description = "Сатирический роман о поиске стула с сокровищами в советской России." },
            new Book { Title = "Шантарам", Author = "Грегори Дэвид Робертс", Category = "Роман", Year = 2003, Price = 650, AvailableCount = 2, Description = "Эпический роман о беглце, который находит новую жизнь в Бомбее." },
            new Book { Title = "Алхимик", Author = "Пауло Коэльо", Category = "Философия", Year = 1988, Price = 350, AvailableCount = 8, Description = "Притча о пастухе Сантьяго, идущем за своей легендой." });

        db.SaveChanges();
    }
}
