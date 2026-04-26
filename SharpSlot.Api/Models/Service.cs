using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharpSlot.Api.Models;

public class Service
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int ServiceId { get; set; }

    [Required]
    [MaxLength(25)]
    public string ServiceName { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string ServiceDescription { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal ServicePrice { get; set; }

    [Required]
    [MaxLength(15)]
    public string ServiceDuration { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<BarberService> BarberServices { get; set; } = [];
    public ICollection<Appointment> Appointments { get; set; } = [];
}
