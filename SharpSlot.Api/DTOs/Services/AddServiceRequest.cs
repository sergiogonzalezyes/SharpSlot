using System.ComponentModel.DataAnnotations;

namespace SharpSlot.Api.DTOs.Services;

public class AddServiceRequest
{
    [Required]
    [MaxLength(25)]
    public string ServiceName { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string ServiceDescription { get; set; } = string.Empty;

    [Required]
    public decimal ServicePrice { get; set; }

    [Required]
    [MaxLength(15)]
    public string ServiceDuration { get; set; } = string.Empty;
}
