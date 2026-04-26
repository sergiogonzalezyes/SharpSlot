namespace SharpSlot.Api.Services;

public interface IEmailService
{
    Task SendAppointmentConfirmationAsync(string toEmail, string customerName, DateTime appointmentTime, string barberName, string serviceName);
    Task SendBarberNotificationAsync(string barberEmail, string barberName, string customerName, DateTime appointmentTime, string serviceName);
}
