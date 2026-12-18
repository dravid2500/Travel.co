
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using assignment.Data;

namespace assignment.Controllers;

public class FlightController : Controller
{
    private readonly ApplicationDbContext _context;

    public FlightController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Display and filter flights
    public async Task<IActionResult> Index(
        string? origin,
        string? destination,
        DateTime? departureDate,
        decimal? minPrice,
        decimal? maxPrice,
        string? sortOrder)
    {
        var flights = _context.Flights.AsQueryable();

        if (!string.IsNullOrWhiteSpace(origin))
        {
            flights = flights.Where(f =>
                EF.Functions.ILike(f.DepartureCity, $"%{origin}%"));
        }

        if (!string.IsNullOrWhiteSpace(destination))
        {
            flights = flights.Where(f =>
                EF.Functions.ILike(f.ArrivalCity, $"%{destination}%"));
        }

        if (departureDate.HasValue)
        {
            var date = DateTime.SpecifyKind(
                departureDate.Value.Date,
                DateTimeKind.Utc);

            var nextDate = date.AddDays(1);

            flights = flights.Where(f =>
                f.DepartureTime >= date &&
                f.DepartureTime < nextDate);
        }

        if (minPrice.HasValue)
        {
            flights = flights.Where(f => f.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            flights = flights.Where(f => f.Price <= maxPrice.Value);
        }

        flights = sortOrder switch
        {
            "price_asc" => flights.OrderBy(f => f.Price),
            "price_desc" => flights.OrderByDescending(f => f.Price),
            _ => flights.OrderBy(f => f.DepartureTime)
        };

        ViewBag.Origin = origin;
        ViewBag.Destination = destination;
        ViewBag.DepartureDate = departureDate?.ToString("yyyy-MM-dd");
        ViewBag.MinPrice = minPrice;
        ViewBag.MaxPrice = maxPrice;
        ViewBag.SortOrder = sortOrder;

        return View(await flights.ToListAsync());
    }

    // Display individual flight details
    public async Task<IActionResult> Details(int id)
    {
        var flight = await _context.Flights
            .FirstOrDefaultAsync(f => f.Id == id);

        if (flight == null)
            return NotFound();

        return View(flight);
    }
}
