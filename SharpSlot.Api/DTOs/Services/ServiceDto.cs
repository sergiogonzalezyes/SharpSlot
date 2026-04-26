namespace SharpSlot.Api.DTOs.Services;

public class ServiceDto
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string ServiceDescription { get; set; } = string.Empty;
    public decimal ServicePrice { get; set; }
    public string ServiceDuration { get; set; } = string.Empty;
    public bool ServiceIsActive { get; set; }
}
