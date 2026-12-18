
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using assignment.Data;

namespace assignment.Controllers
{
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HotelController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            string? city,
            int? minimumRating,
            int? roomsNeeded,
            decimal? minPrice,
            decimal? maxPrice,
            string? sortOrder)
        {
            var hotels = _context.Hotels.AsQueryable();

            if (!string.IsNullOrWhiteSpace(city))
            {
                hotels = hotels.Where(h =>
                    h.City.ToLower().Contains(city.ToLower()));
            }

            if (minimumRating.HasValue)
            {
                hotels = hotels.Where(h =>
                    h.Rating >= minimumRating.Value);
            }

            if (roomsNeeded.HasValue)
            {
                hotels = hotels.Where(h =>
                    h.AvailableRooms >= roomsNeeded.Value);
            }

            if (minPrice.HasValue)
            {
                hotels = hotels.Where(h =>
                    h.PricePerNight >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                hotels = hotels.Where(h =>
                    h.PricePerNight <= maxPrice.Value);
            }

            hotels = sortOrder switch
            {
                "price_asc" => hotels.OrderBy(h => h.PricePerNight),
                "price_desc" => hotels.OrderByDescending(h => h.PricePerNight),
                _ => hotels.OrderBy(h => h.Name)
            };

            ViewBag.City = city;
            ViewBag.MinimumRating = minimumRating;
            ViewBag.RoomsNeeded = roomsNeeded;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.SortOrder = sortOrder;

            return View(await hotels.ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null)
                return NotFound();

            // Get all reviews for this hotel
            var reviews = await _context.HotelReviews
                .Where(r => r.HotelId == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            // Calculate average customer rating
            ViewBag.AverageRating = reviews.Any()
                ? reviews.Average(r => r.Rating)
                : 0;

            ViewBag.ReviewCount = reviews.Count;
            ViewBag.Reviews = reviews;

            // Check whether the logged-in customer has booked this hotel
            // and whether they have already reviewed it.
            if (User.Identity?.IsAuthenticated == true &&
                User.IsInRole("Traveller"))
            {
                var userId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                ViewBag.HasBooked = await _context.Bookings.AnyAsync(b =>
                    b.UserId == userId &&
                    b.ListingId == id &&
                    b.ServiceType == "Hotel");

                ViewBag.ExistingReview = await _context.HotelReviews
                    .FirstOrDefaultAsync(r =>
                        r.HotelId == id &&
                        r.UserId == userId);
            }
            else
            {
                ViewBag.HasBooked = false;
                ViewBag.ExistingReview = null;
            }

            return View(hotel);
        }
    }
}
