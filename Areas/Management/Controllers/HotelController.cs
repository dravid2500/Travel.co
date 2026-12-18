
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using assignment.Data;
using assignment.Models;

namespace assignment.Areas.Management.Controllers
{
    [Area("Management")]
    [Authorize(Roles = "Admin")]
    public class HotelController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public HotelController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // Management list
        public async Task<IActionResult> Manage()
        {
            return View(await _context.Hotels.ToListAsync());
        }

        // Create
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            Hotel hotel,
            string? amenitiesInput,
            IFormFile? imageFile,
            string? imageUrl)
        {
            if (!ModelState.IsValid)
                return View(hotel);

            hotel.Rating = 0;

            hotel.Amenities = string.IsNullOrWhiteSpace(amenitiesInput)
                ? new List<string>()
                : amenitiesInput.Split(
                    ',',
                    StringSplitOptions.TrimEntries |
                    StringSplitOptions.RemoveEmptyEntries).ToList();

            if (imageFile != null && imageFile.Length > 0)
            {
                hotel.ImageUrl = await SaveImage(imageFile);
            }
            else
            {
                hotel.ImageUrl = string.IsNullOrWhiteSpace(imageUrl)
                    ? null
                    : imageUrl.Trim();
            }

            _context.Hotels.Add(hotel);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Hotel created successfully.";

            return RedirectToAction(nameof(Manage));
        }

        // Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var hotel = await _context.Hotels.FindAsync(id);

            if (hotel == null)
                return NotFound();

            return View(hotel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Hotel hotel,
            string? amenitiesInput,
            IFormFile? imageFile,
            string? imageUrl,
            bool removeImage = false)
        {
            if (id != hotel.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(hotel);

            var existingHotel = await _context.Hotels.FindAsync(id);

            if (existingHotel == null)
                return NotFound();

            existingHotel.Name = hotel.Name;
            existingHotel.City = hotel.City;
            existingHotel.Address = hotel.Address;
            existingHotel.PricePerNight = hotel.PricePerNight;
            existingHotel.AvailableRooms = hotel.AvailableRooms;

            // Preserve the existing rating.
            // Management cannot change hotel ratings.

            existingHotel.Amenities = string.IsNullOrWhiteSpace(amenitiesInput)
                ? new List<string>()
                : amenitiesInput.Split(
                    ',',
                    StringSplitOptions.TrimEntries |
                    StringSplitOptions.RemoveEmptyEntries).ToList();

            if (imageFile != null && imageFile.Length > 0)
            {
                DeleteImage(existingHotel.ImageUrl);
                existingHotel.ImageUrl = await SaveImage(imageFile);
            }
            else if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                DeleteImage(existingHotel.ImageUrl);
                existingHotel.ImageUrl = imageUrl.Trim();
            }
            else if (removeImage)
            {
                DeleteImage(existingHotel.ImageUrl);
                existingHotel.ImageUrl = null;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Hotel updated successfully.";

            return RedirectToAction(nameof(Manage));
        }

        // Delete confirmation
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var hotel = await _context.Hotels
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hotel == null)
                return NotFound();

            return View(hotel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);

            if (hotel != null)
            {
                DeleteImage(hotel.ImageUrl);

                _context.Hotels.Remove(hotel);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Hotel deleted successfully.";

            return RedirectToAction(nameof(Manage));
        }

        // Save uploaded image
        private async Task<string> SaveImage(IFormFile imageFile)
        {
            var uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "images",
                "hotels");

            Directory.CreateDirectory(uploadsFolder);

            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (!allowedExtensions.Contains(extension))
                throw new InvalidOperationException(
                    "Only JPG, PNG and WEBP images are allowed.");

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/images/hotels/{fileName}";
        }

        // Delete uploaded image
        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl) ||
                !imageUrl.StartsWith(
                    "/images/hotels/",
                    StringComparison.OrdinalIgnoreCase))
                return;

            var fileName = Path.GetFileName(imageUrl);

            if (string.IsNullOrWhiteSpace(fileName))
                return;

            var filePath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "hotels",
                fileName);

            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
