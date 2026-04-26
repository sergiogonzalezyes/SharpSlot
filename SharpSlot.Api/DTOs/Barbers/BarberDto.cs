namespace SharpSlot.Api.DTOs.Barbers;

public class BarberDto
{
    public int UserId { get; set; }
    public string FName { get; set; } = string.Empty;
    public string LName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public List<BarberServiceDto> Services { get; set; } = [];
}

public class BarberServiceDto
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string ServiceDescription { get; set; } = string.Empty;
    public decimal ServicePrice { get; set; }
    public string ServiceDuration { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
