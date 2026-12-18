using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using assignment.Data;

namespace assignment.Controllers
{
    public class CarRentalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CarRentalController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CarRental
        public async Task<IActionResult> Index(string? pickupLocation, string? carType)
        {
            var carRentals = _context.CarRentals.AsQueryable();

            if (!string.IsNullOrEmpty(pickupLocation))
            {
                carRentals = carRentals.Where(c =>
                    c.PickupLocation.Contains(pickupLocation));
            }

            if (!string.IsNullOrEmpty(carType))
            {
                carRentals = carRentals.Where(c =>
                    c.CarType.Contains(carType));
            }

            ViewBag.PickupLocation = pickupLocation;
            ViewBag.CarType = carType;

            return View(await carRentals.ToListAsync());
        }

        // GET: CarRental/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var carRental = await _context.CarRentals
                .FirstOrDefaultAsync(c => c.CarRentalId == id);

            if (carRental == null)
                return NotFound();

            return View(carRental);
        }
    }
}