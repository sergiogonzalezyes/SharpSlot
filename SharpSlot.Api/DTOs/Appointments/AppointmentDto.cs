namespace SharpSlot.Api.DTOs.Appointments;

public class AppointmentDto
{
    public int AppointmentId { get; set; }
    public DateTime AppointmentDateTime { get; set; }
    public DateTime AppointmentEndDateTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? PaymentId { get; set; }
    public int? ServiceId { get; set; }
    public int BarberUserId { get; set; }
    public int CustomerUserId { get; set; }
    public string FName { get; set; } = string.Empty;
    public string LName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? ServiceName { get; set; }
    public string? ServiceDescription { get; set; }
    public decimal? ServicePrice { get; set; }
    public string? PaymentTypeName { get; set; }
}

public class DailyAppointmentDto
{
    public int Id { get; set; }
    public DateTime AppointmentDateTime { get; set; }
    public DateTime AppointmentEndDateTime { get; set; }
    public string Status { get; set; } = string.Empty;
    public CustomerSummaryDto Customer { get; set; } = null!;
    public ServiceSummaryDto? Service { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string? PaymentMethod { get; set; }
}

public class CustomerSummaryDto
{
    public int CustomerUserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}

public class ServiceSummaryDto
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string ServiceDescription { get; set; } = string.Empty;
    public decimal ServicePrice { get; set; }
    public string ServiceDuration { get; set; } = string.Empty;
}
