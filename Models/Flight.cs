using System.ComponentModel.DataAnnotations;

namespace assignment.Models;

public class Flight
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Airline is required.")]
    [StringLength(100)]
    public string Airline { get; set; } = string.Empty;

    [Required(ErrorMessage = "Departure city is required.")]
    [StringLength(100)]
    public string DepartureCity { get; set; } = string.Empty;

    [Required(ErrorMessage = "Arrival city is required.")]
    [StringLength(100)]
    public string ArrivalCity { get; set; } = string.Empty;

    [Required(ErrorMessage = "Departure time is required.")]
    public DateTime DepartureTime { get; set; }

    [Required(ErrorMessage = "Arrival time is required.")]
    public DateTime ArrivalTime { get; set; }

    [Range(0.01, 100000, ErrorMessage = "Price must be greater than zero.")]
    public decimal Price { get; set; }

    [Range(0, 10000, ErrorMessage = "Available seats cannot be negative.")]
    public int AvailableSeats { get; set; }
}