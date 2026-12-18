using System.ComponentModel.DataAnnotations;

namespace assignment.Models;

public class CarRental
{
    public int CarRentalId { get; set; }

    [Required(ErrorMessage = "Rental company is required.")]
    [StringLength(100)]
    public string RentalCompany { get; set; } = string.Empty;

    [Required(ErrorMessage = "Car model is required.")]
    [StringLength(100)]
    public string CarModel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Car type is required.")]
    [StringLength(50)]
    public string CarType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Pickup location is required.")]
    [StringLength(100)]
    public string PickupLocation { get; set; } = string.Empty;

    [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero.")]
    public decimal PricePerDay { get; set; }

    [Range(0, 10000, ErrorMessage = "Cars available cannot be negative.")]
    public int CarsAvailable { get; set; }

    public string? ImageUrl { get; set; }
}