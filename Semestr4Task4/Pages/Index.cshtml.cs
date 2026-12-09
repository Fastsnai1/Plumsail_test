using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Semestr4Task4.Data;
using Semestr4Task4.Models;

namespace Semestr4Task4.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public List<Book> Books { get; set; } = new();

    public List<string> Categories { get; set; } = new();

    public List<string> Authors { get; set; } = new();

    public List<int> Years { get; set; } = new();

    public string? Category { get; set; }

    public string? Author { get; set; }

    public int? Year { get; set; }

    public string? Sort { get; set; }

    public bool Desc { get; set; }

    public async Task OnGetAsync(string? category, string? author, int? year, string? sort, bool desc)
    {
        Category = category;
        Author = author;
        Year = year;
        Sort = sort;
        Desc = desc;

        IQueryable<Book> query = _db.Books.Where(b => b.Status == "Active");

        if (!string.IsNullOrEmpty(Category))
        {
            query = query.Where(b => b.Category == Category);
        }

        if (!string.IsNullOrEmpty(Author))
        {
            query = query.Where(b => b.Author == Author);
        }

        if (Year.HasValue)
        {
            query = query.Where(b => b.Year == Year.Value);
        }

        query = Sort switch
        {
            "category" => Desc ? query.OrderByDescending(b => b.Category).ThenBy(b => b.Title) : query.OrderBy(b => b.Category).ThenBy(b => b.Title),
            "author" => Desc ? query.OrderByDescending(b => b.Author).ThenBy(b => b.Title) : query.OrderBy(b => b.Author).ThenBy(b => b.Title),
            "year" => Desc ? query.OrderByDescending(b => b.Year).ThenBy(b => b.Title) : query.OrderBy(b => b.Year).ThenBy(b => b.Title),
            _ => query.OrderBy(b => b.Title)
        };

        Books = await query.ToListAsync();

        IQueryable<Book> baseQuery = _db.Books.Where(b => b.Status == "Active");
        Categories = await baseQuery.Select(b => b.Category).Distinct().OrderBy(c => c).ToListAsync();
        Authors = await baseQuery.Select(b => b.Author).Distinct().OrderBy(a => a).ToListAsync();
        Years = await baseQuery.Select(b => b.Year).Distinct().OrderByDescending(y => y).ToListAsync();
    }
}
