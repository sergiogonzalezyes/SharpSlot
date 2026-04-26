using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharpSlot.Api.Models;

public class Schedule
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ScheduleId { get; set; }

    [Required]
    public int BarberUserId { get; set; }

    [Required]
    [MaxLength(9)]
    public string DayOfWeek { get; set; } = string.Empty;

    [Required]
    public DateTime StartTime { get; set; }

    [Required]
    public DateTime EndTime { get; set; }

    [MaxLength(12)]
    public string Status { get; set; } = "Available";

    // Navigation properties
    [ForeignKey(nameof(BarberUserId))]
    public User Barber { get; set; } = null!;

    public Appointment? Appointment { get; set; }
}
