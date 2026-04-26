using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharpSlot.Api.Models;

public class BarberService
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int BarberServiceId { get; set; }

    [Required]
    public int BarberUserId { get; set; }

    public int? ServiceId { get; set; }

    [Required]
    [MaxLength(10)]
    public string Status { get; set; } = "Disabled";

    // Navigation properties
    [ForeignKey(nameof(BarberUserId))]
    public User Barber { get; set; } = null!;

    [ForeignKey(nameof(ServiceId))]
    public Service? Service { get; set; }
}
