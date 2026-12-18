using System.ComponentModel.DataAnnotations;

namespace assignment.Models;

public class HotelReview
{
    public int Id { get; set; }

    [Required]
    public int HotelId { get; set; }

    public Hotel? Hotel { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public int BookingId { get; set; }

    [Range(1, 5, ErrorMessage = "Please select between 1 and 5 stars.")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Please write a review.")]
    [StringLength(1000)]
    public string Comment { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}