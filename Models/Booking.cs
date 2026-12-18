using System.ComponentModel.DataAnnotations;

namespace assignment.Models;

public class Booking
{
    public int BookingId { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public string ServiceType { get; set; } = string.Empty;

    public int ListingId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }

    public DateTime BookingDate { get; set; }

    public DateTime? ServiceDate { get; set; }

    public int Duration { get; set; }

    public decimal TotalPrice { get; set; }
}