using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharpSlot.Api.Models;

public class PaymentType
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int PaymentTypeId { get; set; }

    [Required]
    [MaxLength(20)]
    public string PaymentTypeName { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Appointment> Appointments { get; set; } = [];
}
