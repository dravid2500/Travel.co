using System.ComponentModel.DataAnnotations;

namespace assignment.Models;

public class Hotel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hotel name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "City is required.")]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required.")]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero.")]
    public decimal PricePerNight { get; set; }

    [Range(0, 10000, ErrorMessage = "Available rooms cannot be negative.")]
    public int AvailableRooms { get; set; }

    [Range(0, 5)]
    public int Rating { get; set; } = 0;

    public List<string> Amenities { get; set; } = new();
}