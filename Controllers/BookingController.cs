
using System.Security.Claims;
using assignment.Data;
using assignment.Models;
using assignment.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace assignment.Controllers;

[Authorize(Roles = "Traveller")]
public class BookingController : Controller
{
    private readonly ApplicationDbContext _context;

    public BookingController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Booking/Create
    public async Task<IActionResult> Create(string serviceType, int listingId)
    {
        var model = await BuildBookingViewModel(serviceType, listingId);

        if (model == null)
            return NotFound();

        return View(model);
    }

    // POST: Booking/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingViewModel model)
    {
        var listing = await BuildBookingViewModel(
            model.ServiceType, model.ListingId);

        if (listing == null)
            return NotFound();

        model.ListingName = listing.ListingName;
        model.ListingDetails = listing.ListingDetails;
        model.UnitPrice = listing.UnitPrice;
        model.AvailableQuantity = listing.AvailableQuantity;

        if (model.Quantity > listing.AvailableQuantity)
        {
            ModelState.AddModelError(
                nameof(model.Quantity),
                $"Only {listing.AvailableQuantity} are currently available.");
        }

        if (model.ServiceType == "Flight")
        {
            model.Duration = 1;
        }
        else
        {
            if (!model.ServiceDate.HasValue)
            {
                ModelState.AddModelError(
                    nameof(model.ServiceDate),
                    "Please select a date.");
            }
            else if (model.ServiceDate.Value.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    nameof(model.ServiceDate),
                    "Please select a future date.");
            }
        }

        if (!ModelState.IsValid)
            return View(model);

        decimal totalPrice = model.ServiceType switch
        {
            "Flight" => listing.UnitPrice * model.Quantity,
            "Hotel" => listing.UnitPrice * model.Quantity * model.Duration,
            "CarRental" => listing.UnitPrice * model.Duration,
            _ => 0
        };

        switch (model.ServiceType)
        {
            case "Flight":
                var flight = await _context.Flights.FindAsync(model.ListingId);
                if (flight == null || flight.AvailableSeats < model.Quantity)
                    return NotFound();

                flight.AvailableSeats -= model.Quantity;
                break;

            case "Hotel":
                var hotel = await _context.Hotels.FindAsync(model.ListingId);
                if (hotel == null || hotel.AvailableRooms < model.Quantity)
                    return NotFound();

                hotel.AvailableRooms -= model.Quantity;
                break;

            case "CarRental":
                var car = await _context.CarRentals.FindAsync(model.ListingId);
                if (car == null || car.CarsAvailable < 1)
                    return NotFound();

                car.CarsAvailable -= 1;
                break;

            default:
                return NotFound();
        }

        var booking = new Booking
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            ServiceType = model.ServiceType,
            ListingId = model.ListingId,
            Quantity = model.ServiceType == "CarRental" ? 1 : model.Quantity,
            BookingDate = DateTime.UtcNow,

            // Convert the submitted date to UTC for PostgreSQL.
            ServiceDate = model.ServiceDate.HasValue
                ? DateTime.SpecifyKind(model.ServiceDate.Value, DateTimeKind.Utc)
                : null,

            Duration = model.Duration,
            TotalPrice = totalPrice
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        TempData["BookingMessage"] =
            $"Booking confirmed! Reference: {booking.BookingId}. Total price: {totalPrice:C}";

        return RedirectToAction(nameof(MyBookings));
    }

    // GET: Booking/MyBookings
    public async Task<IActionResult> MyBookings()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var bookings = await _context.Bookings
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

        return View(bookings);
    }

    private async Task<BookingViewModel?> BuildBookingViewModel(
        string serviceType, int listingId)
    {
        switch (serviceType)
        {
            case "Flight":
                var flight = await _context.Flights.FindAsync(listingId);

                if (flight == null)
                    return null;

                return new BookingViewModel
                {
                    ListingId = flight.Id,
                    ServiceType = "Flight",
                    ListingName = flight.Airline,
                    ListingDetails = $"{flight.DepartureCity} to {flight.ArrivalCity}",
                    UnitPrice = flight.Price,
                    AvailableQuantity = flight.AvailableSeats
                };

            case "Hotel":
                var hotel = await _context.Hotels.FindAsync(listingId);

                if (hotel == null)
                    return null;

                return new BookingViewModel
                {
                    ListingId = hotel.Id,
                    ServiceType = "Hotel",
                    ListingName = hotel.Name,
                    ListingDetails = $"{hotel.City} - {hotel.Address}",
                    UnitPrice = hotel.PricePerNight,
                    AvailableQuantity = hotel.AvailableRooms
                };

            case "CarRental":
                var car = await _context.CarRentals.FindAsync(listingId);

                if (car == null)
                    return null;

                return new BookingViewModel
                {
                    ListingId = car.CarRentalId,
                    ServiceType = "CarRental",
                    ListingName = $"{car.RentalCompany} - {car.CarModel}",
                    ListingDetails = $"{car.CarType} - Pickup: {car.PickupLocation}",
                    UnitPrice = car.PricePerDay,
                    AvailableQuantity = car.CarsAvailable
                };

            default:
                return null;
        }
    }
}
