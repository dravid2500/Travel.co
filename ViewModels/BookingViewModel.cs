using System.ComponentModel.DataAnnotations;

namespace assignment.ViewModels;

public class BookingViewModel
{
    public int ListingId { get; set; }

    public string ServiceType { get; set; } = string.Empty;

    public string ListingName { get; set; } = string.Empty;

    public string ListingDetails { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }

    public int AvailableQuantity { get; set; }

    [Range(1, 100, ErrorMessage = "Quantity must be at least 1.")]
    public int Quantity { get; set; } = 1;

    [DataType(DataType.Date)]
    public DateTime? ServiceDate { get; set; }

    [Range(1, 365, ErrorMessage = "Duration must be at least 1.")]
    public int Duration { get; set; } = 1;
}