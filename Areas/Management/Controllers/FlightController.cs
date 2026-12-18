
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using assignment.Data;
using assignment.Models;

namespace assignment.Areas.Management.Controllers;

[Area("Management")]
[Authorize(Roles = "Admin")]
public class FlightController : Controller
{
    private readonly ApplicationDbContext _context;

    public FlightController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Management list
    public async Task<IActionResult> Manage()
    {
        return View(await _context.Flights.ToListAsync());
    }

    // Create
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Flight flight)
    {
        if (!ModelState.IsValid)
            return View(flight);

        _context.Flights.Add(flight);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Flight created successfully.";

        return RedirectToAction(nameof(Manage));
    }

    // Edit
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var flight = await _context.Flights.FindAsync(id);

        if (flight == null)
            return NotFound();

        return View(flight);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Flight flight)
    {
        if (id != flight.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(flight);

        _context.Flights.Update(flight);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Flight updated successfully.";

        return RedirectToAction(nameof(Manage));
    }

    // Delete confirmation
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var flight = await _context.Flights
            .FirstOrDefaultAsync(f => f.Id == id);

        if (flight == null)
            return NotFound();

        return View(flight);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var flight = await _context.Flights.FindAsync(id);

        if (flight != null)
        {
            _context.Flights.Remove(flight);
            await _context.SaveChangesAsync();
        }

        TempData["SuccessMessage"] = "Flight deleted successfully.";

        return RedirectToAction(nameof(Manage));
    }
}