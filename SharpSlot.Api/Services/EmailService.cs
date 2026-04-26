using System.Net;
using System.Net.Mail;

namespace SharpSlot.Api.Services;

public class EmailService(IConfiguration config) : IEmailService
{
    private readonly string _fromAddress = config["Email:Address"] ?? throw new InvalidOperationException("Email:Address is not configured.");
    private readonly string _password = config["Email:Password"] ?? throw new InvalidOperationException("Email:Password is not configured.");

    public async Task SendAppointmentConfirmationAsync(
        string toEmail, string customerName, DateTime appointmentTime, string barberName, string serviceName)
    {
        var subject = "Appointment Confirmation - SharpSlot";
        var body = $"""
            Hi {customerName},

            Your appointment has been confirmed!

            Service: {serviceName}
            Barber: {barberName}
            Date & Time: {appointmentTime:dddd, MMMM d yyyy 'at' h:mm tt}

            Thank you for booking with SharpSlot.
            """;

        await SendAsync(toEmail, subject, body);
    }

    public async Task SendBarberNotificationAsync(
        string barberEmail, string barberName, string customerName, DateTime appointmentTime, string serviceName)
    {
        var subject = "New Appointment - SharpSlot";
        var body = $"""
            Hi {barberName},

            You have a new appointment booked.

            Customer: {customerName}
            Service: {serviceName}
            Date & Time: {appointmentTime:dddd, MMMM d yyyy 'at' h:mm tt}
            """;

        await SendAsync(barberEmail, subject, body);
    }

    private async Task SendAsync(string toEmail, string subject, string body)
    {
        using var client = new SmtpClient("smtp-mail.outlook.com", 587)
        {
            EnableSsl = true,
            Credentials = new NetworkCredential(_fromAddress, _password)
        };

        var message = new MailMessage(_fromAddress, toEmail, subject, body);
        await client.SendMailAsync(message);
    }
}
