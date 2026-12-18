
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using assignment.Data;
using assignment.Models;

namespace assignment.Areas.Management.Controllers
{
    [Area("Management")]
    [Authorize(Roles = "Admin")]
    public class CarRentalController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CarRentalController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Management/CarRental/Manage
        public async Task<IActionResult> Manage()
        {
            return View(await _context.CarRentals.ToListAsync());
        }

        // GET: Management/CarRental/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Management/CarRental/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CarRental carRental,
            IFormFile? imageFile,
            string? imageUrl)
        {
            if (!ModelState.IsValid)
                return View(carRental);

            if (imageFile != null && imageFile.Length > 0)
            {
                carRental.ImageUrl = await SaveImage(imageFile);
            }
            else
            {
                carRental.ImageUrl = string.IsNullOrWhiteSpace(imageUrl)
                    ? null
                    : imageUrl.Trim();
            }

            _context.CarRentals.Add(carRental);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Car rental created successfully.";

            return RedirectToAction(nameof(Manage));
        }

        // GET: Management/CarRental/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var carRental = await _context.CarRentals.FindAsync(id);

            if (carRental == null)
                return NotFound();

            return View(carRental);
        }

        // POST: Management/CarRental/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            CarRental carRental,
            IFormFile? imageFile,
            string? imageUrl,
            bool removeImage = false)
        {
            if (id != carRental.CarRentalId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(carRental);

            var existingCarRental = await _context.CarRentals.FindAsync(id);

            if (existingCarRental == null)
                return NotFound();

            existingCarRental.RentalCompany = carRental.RentalCompany;
            existingCarRental.CarModel = carRental.CarModel;
            existingCarRental.CarType = carRental.CarType;
            existingCarRental.PickupLocation = carRental.PickupLocation;
            existingCarRental.PricePerDay = carRental.PricePerDay;
            existingCarRental.CarsAvailable = carRental.CarsAvailable;

            if (imageFile != null && imageFile.Length > 0)
            {
                DeleteImage(existingCarRental.ImageUrl);
                existingCarRental.ImageUrl = await SaveImage(imageFile);
            }
            else if (!string.IsNullOrWhiteSpace(imageUrl))
            {
                DeleteImage(existingCarRental.ImageUrl);
                existingCarRental.ImageUrl = imageUrl.Trim();
            }
            else if (removeImage)
            {
                DeleteImage(existingCarRental.ImageUrl);
                existingCarRental.ImageUrl = null;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Car rental updated successfully.";

            return RedirectToAction(nameof(Manage));
        }

        // GET: Management/CarRental/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var carRental = await _context.CarRentals
                .FirstOrDefaultAsync(c => c.CarRentalId == id);

            if (carRental == null)
                return NotFound();

            return View(carRental);
        }

        // POST: Management/CarRental/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var carRental = await _context.CarRentals.FindAsync(id);

            if (carRental != null)
            {
                DeleteImage(carRental.ImageUrl);

                _context.CarRentals.Remove(carRental);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Car rental deleted successfully.";

            return RedirectToAction(nameof(Manage));
        }

        // Save uploaded image
        private async Task<string> SaveImage(IFormFile imageFile)
        {
            var uploadsFolder = Path.Combine(
                _environment.WebRootPath,
                "images",
                "cars");

            Directory.CreateDirectory(uploadsFolder);

            var extension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

            if (!allowedExtensions.Contains(extension))
                throw new InvalidOperationException("Only JPG, PNG and WEBP images are allowed.");

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/images/cars/{fileName}";
        }

        // Delete uploaded image
        private void DeleteImage(string? imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl) ||
                !imageUrl.StartsWith("/images/cars/", StringComparison.OrdinalIgnoreCase))
                return;

            var fileName = Path.GetFileName(imageUrl);

            if (string.IsNullOrWhiteSpace(fileName))
                return;

            var filePath = Path.Combine(
                _environment.WebRootPath,
                "images",
                "cars",
                fileName);

            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }
    }
}
