using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Semestr4Task5.Data;
using Semestr4Task5.Models;
using Semestr4Task5.Services;

namespace Semestr4Task5.Pages.Trips;

[Authorize]
public class CreateModel : PageModel
{
    private readonly AppDbContext _db;

    public CreateModel(AppDbContext db) => _db = db;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Введите название путешествия")]
        [StringLength(100, ErrorMessage = "Максимум 100 символов")]
        public string Title { get; set; } = "";

        [StringLength(2000, ErrorMessage = "Максимум 2000 символов")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Введите страну")]
        [StringLength(100)]
        public string Country { get; set; } = "";

        [Required(ErrorMessage = "Введите город")]
        [StringLength(100)]
        public string City { get; set; } = "";

        [Range(-90, 90, ErrorMessage = "Широта должна быть от -90 до 90")]
        public double Latitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Долгота должна быть от -180 до 180")]
        public double Longitude { get; set; }

        [Range(0, 100000000, ErrorMessage = "Стоимость не может быть отрицательной")]
        public decimal Cost { get; set; }

        public string Currency { get; set; } = "RUB";

        [Range(1, 5)]
        public int RatingTransport { get; set; } = 3;

        [Range(1, 5)]
        public int RatingSafety { get; set; } = 3;

        [Range(1, 5)]
        public int RatingCrowd { get; set; } = 3;

        [Range(1, 5)]
        public int RatingNature { get; set; } = 3;

        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (Input.StartDate is not null && Input.EndDate is not null && Input.EndDate < Input.StartDate)
        {
            ModelState.AddModelError("Input.EndDate", "Дата окончания не может быть раньше даты начала");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = User.GetUserId()!.Value;

        var trip = new Trip
        {
            Title = Input.Title,
            Description = Input.Description,
            Country = Input.Country,
            City = Input.City,
            Latitude = Input.Latitude,
            Longitude = Input.Longitude,
            Cost = Input.Cost,
            Currency = Input.Currency,
            RatingTransport = Input.RatingTransport,
            RatingSafety = Input.RatingSafety,
            RatingCrowd = Input.RatingCrowd,
            RatingNature = Input.RatingNature,
            StartDate = Input.StartDate,
            EndDate = Input.EndDate,
            UserId = userId,
        };

        _db.Trips.Add(trip);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Путешествие успешно добавлено!";
        return RedirectToPage("My");
    }
}
