using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharpSlot.Api.Models;

public class Appointment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int AppointmentId { get; set; }

    [Required]
    [MaxLength(15)]
    public string FName { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string LName { get; set; } = string.Empty;

    [Required]
    [MaxLength(25)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public int CustomerUserId { get; set; }

    [Required]
    public int BarberUserId { get; set; }

    [Required]
    public DateTime AppointmentDateTime { get; set; }

    [Required]
    public DateTime AppointmentEndDateTime { get; set; }

    [Required]
    [MaxLength(10)]
    public string Status { get; set; } = "Confirmed";

    public int? PaymentTypeId { get; set; }

    public int? ServiceId { get; set; }

    public int? ScheduleId { get; set; }

    // Navigation properties
    [ForeignKey(nameof(CustomerUserId))]
    public User Customer { get; set; } = null!;

    [ForeignKey(nameof(BarberUserId))]
    public User Barber { get; set; } = null!;

    [ForeignKey(nameof(PaymentTypeId))]
    public PaymentType? PaymentType { get; set; }

    [ForeignKey(nameof(ServiceId))]
    public Service? Service { get; set; }

    [ForeignKey(nameof(ScheduleId))]
    public Schedule? Schedule { get; set; }

    public ICollection<Review> Reviews { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
    public ICollection<CustomerHistory> CustomerHistories { get; set; } = [];
}
