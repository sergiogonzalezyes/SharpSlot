using System.ComponentModel.DataAnnotations;

namespace SharpSlot.Api.DTOs.Appointments;

public class CreateBookingRequest
{
    [Required]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Phone { get; set; } = string.Empty;

    [Required]
    public int BarberId { get; set; }

    [Required]
    public DateOnly Date { get; set; }

    [Required]
    public string StartTime { get; set; } = string.Empty;

    [Required]
    public string EndTime { get; set; } = string.Empty;

    [Required]
    public int ServiceId { get; set; }

    [Required]
    public int CustomerId { get; set; }

    [Required]
    public int PaymentMethod { get; set; }
}
