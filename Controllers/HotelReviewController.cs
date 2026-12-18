
using System.Security.Claims;
using assignment.Data;
using assignment.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace assignment.Controllers;

[Authorize(Roles = "Traveller")]
public class HotelReviewController : Controller
{
    private readonly ApplicationDbContext _context;

    public HotelReviewController(ApplicationDbContext context)
    {
        _context = context;
    }

    // CREATE REVIEW - GET
    [HttpGet]
    public async Task<IActionResult> Create(int hotelId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var hotel = await _context.Hotels
            .FirstOrDefaultAsync(h => h.Id == hotelId);

        if (hotel == null)
            return NotFound();

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b =>
                b.UserId == userId &&
                b.ListingId == hotelId &&
                b.ServiceType == "Hotel");

        if (booking == null)
            return Forbid();

        var existingReview = await _context.HotelReviews
            .AnyAsync(r => r.HotelId == hotelId && r.UserId == userId);

        if (existingReview)
        {
            return RedirectToAction("Details", "Hotel",
                new { area = "", id = hotelId });
        }

        ViewBag.HotelName = hotel.Name;

        var review = new HotelReview
        {
            HotelId = hotelId,
            BookingId = booking.BookingId
        };

        return View(review);
    }

    // CREATE REVIEW - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(HotelReview review)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var hotel = await _context.Hotels
            .FirstOrDefaultAsync(h => h.Id == review.HotelId);

        if (hotel == null)
            return NotFound();

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b =>
                b.UserId == userId &&
                b.ListingId == review.HotelId &&
                b.ServiceType == "Hotel");

        if (booking == null)
            return Forbid();

        var existingReview = await _context.HotelReviews
            .AnyAsync(r =>
                r.HotelId == review.HotelId &&
                r.UserId == userId);

        if (existingReview)
        {
            return RedirectToAction("Details", "Hotel",
                new { area = "", id = review.HotelId });
        }

        // Remove validation errors for server-controlled properties.
        ModelState.Remove(nameof(HotelReview.UserId));
        ModelState.Remove(nameof(HotelReview.BookingId));
        ModelState.Remove(nameof(HotelReview.CreatedAt));
        ModelState.Remove(nameof(HotelReview.UpdatedAt));
        ModelState.Remove(nameof(HotelReview.Hotel));

        // Assign server-controlled values.
        review.UserId = userId!;
        review.BookingId = booking.BookingId;
        review.CreatedAt = DateTime.UtcNow;

        // Validate the review.
        if (!ModelState.IsValid)
        {
            ViewBag.HotelName = hotel.Name;
            return View(review);
        }

        _context.HotelReviews.Add(review);

        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "Hotel",
            new { area = "", id = review.HotelId });
    }

    // EDIT REVIEW - GET
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var review = await _context.HotelReviews
            .FirstOrDefaultAsync(r =>
                r.Id == id &&
                r.UserId == userId);

        if (review == null)
            return NotFound();

        return View(review);
    }

    // EDIT REVIEW - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, HotelReview review)
    {
        if (id != review.Id)
            return NotFound();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var existingReview = await _context.HotelReviews
            .FirstOrDefaultAsync(r =>
                r.Id == id &&
                r.UserId == userId);

        if (existingReview == null)
            return NotFound();

        ModelState.Remove(nameof(HotelReview.UserId));
        ModelState.Remove(nameof(HotelReview.BookingId));
        ModelState.Remove(nameof(HotelReview.CreatedAt));
        ModelState.Remove(nameof(HotelReview.UpdatedAt));
        ModelState.Remove(nameof(HotelReview.HotelId));
        ModelState.Remove(nameof(HotelReview.Hotel));

        if (!ModelState.IsValid)
            return View(review);

        existingReview.Rating = review.Rating;
        existingReview.Comment = review.Comment;
        existingReview.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "Hotel",
            new { area = "", id = existingReview.HotelId });
    }

    // DELETE REVIEW - POST
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var review = await _context.HotelReviews
            .FirstOrDefaultAsync(r =>
                r.Id == id &&
                r.UserId == userId);

        if (review == null)
            return NotFound();

        var hotelId = review.HotelId;

        _context.HotelReviews.Remove(review);

        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "Hotel",
            new { area = "", id = hotelId });
    }
}
