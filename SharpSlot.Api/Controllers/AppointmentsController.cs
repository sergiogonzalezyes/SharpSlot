using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharpSlot.Api.Data;
using SharpSlot.Api.DTOs.Appointments;
using SharpSlot.Api.Models;
using SharpSlot.Api.Services;

namespace SharpSlot.Api.Controllers;

[ApiController]
[Authorize]
public class AppointmentsController(AppDbContext db, IEmailService emailService) : ControllerBase
{
    [HttpPost("/bookings")]
    public async Task<IActionResult> CreateBooking([FromBody] CreateBookingRequest request)
    {
        var barber = await db.Users.FindAsync(request.BarberId);
        if (barber is null)
            return NotFound(new { error = "Barber not found" });

        if (!TimeSpan.TryParse(request.StartTime, out var startSpan) ||
            !TimeSpan.TryParse(request.EndTime, out var endSpan))
            return BadRequest(new { error = "Invalid time format" });

        var startDt = request.Date.ToDateTime(TimeOnly.MinValue) + startSpan;
        var endDt = request.Date.ToDateTime(TimeOnly.MinValue) + endSpan;

        var schedule = await db.Schedules.FirstOrDefaultAsync(s =>
            s.BarberUserId == request.BarberId &&
            s.StartTime == startDt &&
            s.EndTime == endDt &&
            s.Status == "Available");

        if (schedule is null)
            return BadRequest(new { error = "Selected schedule not found" });

        var appointment = new Appointment
        {
            FName = request.FirstName,
            LName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.Phone,
            CustomerUserId = request.CustomerId,
            BarberUserId = request.BarberId,
            AppointmentDateTime = startDt,
            AppointmentEndDateTime = endDt,
            Status = "Confirmed",
            PaymentTypeId = request.PaymentMethod,
            ServiceId = request.ServiceId,
            ScheduleId = schedule.ScheduleId
        };

        db.Appointments.Add(appointment);
        schedule.Status = "Unavailable";
        await db.SaveChangesAsync();

        var service = await db.Services.FindAsync(request.ServiceId);
        var notification = new Notification
        {
            UserId = request.CustomerId,
            AppointmentId = appointment.AppointmentId,
            Message = $"Your appointment for {service?.ServiceName ?? "a service"} has been booked.",
            NotificationType = "Confirmation",
            NotificationDateTime = DateTime.UtcNow,
            NotificationStatus = "Unread"
        };

        db.Notifications.Add(notification);
        await db.SaveChangesAsync();

        // Send emails (fire-and-forget — don't fail the booking if email fails)
        var barberName = $"{barber.FName} {barber.LName}";
        var customerName = $"{request.FirstName} {request.LastName}";
        var serviceName = service?.ServiceName ?? "appointment";

        _ = emailService.SendAppointmentConfirmationAsync(request.Email, customerName, startDt, barberName, serviceName);
        _ = emailService.SendBarberNotificationAsync(barber.Email, barberName, customerName, startDt, serviceName);

        return CreatedAtAction(null, new { message = "Appointment created successfully" });
    }

    [HttpGet("/appointments/{appointmentId:int}")]
    public async Task<IActionResult> GetAppointment(int appointmentId)
    {
        var appt = await db.Appointments
            .Include(a => a.Service)
            .Include(a => a.PaymentType)
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

        if (appt is null)
            return NotFound(new { error = "Appointment not found" });

        return Ok(new AppointmentDto
        {
            AppointmentId = appt.AppointmentId,
            AppointmentDateTime = appt.AppointmentDateTime,
            AppointmentEndDateTime = appt.AppointmentEndDateTime,
            Status = appt.Status,
            PaymentId = appt.PaymentTypeId,
            ServiceId = appt.ServiceId,
            BarberUserId = appt.BarberUserId,
            CustomerUserId = appt.CustomerUserId,
            FName = appt.FName,
            LName = appt.LName,
            Email = appt.Email,
            PhoneNumber = appt.PhoneNumber,
            ServiceName = appt.Service?.ServiceName,
            ServiceDescription = appt.Service?.ServiceDescription,
            ServicePrice = appt.Service?.ServicePrice,
            PaymentTypeName = appt.PaymentType?.PaymentTypeName
        });
    }

    [HttpGet("/dailyappointments/{userId:int}/{date}")]
    public async Task<IActionResult> GetDailyAppointments(int userId, string date)
    {
        if (!DateTime.TryParse(date, out var parsedDate))
            return BadRequest(new { error = "Invalid date format" });

        var appointments = await db.Appointments
            .Where(a => a.BarberUserId == userId && a.AppointmentDateTime.Date == parsedDate.Date)
            .Include(a => a.Customer)
            .Include(a => a.Service)
            .Include(a => a.PaymentType)
            .OrderBy(a => a.AppointmentDateTime)
            .ToListAsync();

        var result = appointments.Select(a => new DailyAppointmentDto
        {
            Id = a.AppointmentId,
            AppointmentDateTime = a.AppointmentDateTime,
            AppointmentEndDateTime = a.AppointmentEndDateTime,
            Status = a.Status,
            Customer = new CustomerSummaryDto
            {
                CustomerUserId = a.CustomerUserId,
                Email = a.Customer.Email,
                FirstName = a.Customer.FName,
                LastName = a.Customer.LName,
                PhoneNumber = a.Customer.PhoneNumber
            },
            Service = a.Service is null ? null : new ServiceSummaryDto
            {
                ServiceId = a.Service.ServiceId,
                ServiceName = a.Service.ServiceName,
                ServiceDescription = a.Service.ServiceDescription,
                ServicePrice = a.Service.ServicePrice,
                ServiceDuration = a.Service.ServiceDuration
            },
            StartTime = a.AppointmentDateTime.ToString("HH:mm:ss"),
            EndTime = a.AppointmentEndDateTime.ToString("HH:mm:ss"),
            PaymentMethod = a.PaymentType?.PaymentTypeName
        }).ToList();

        return Ok(new { appointments = result });
    }

    [HttpGet("/weeklyappointments/{userId:int}")]
    public async Task<IActionResult> GetAllAppointments(int userId)
    {
        var appointments = await db.Appointments
            .Where(a => a.BarberUserId == userId)
            .Include(a => a.Customer)
            .Include(a => a.Service)
            .Include(a => a.PaymentType)
            .OrderBy(a => a.AppointmentDateTime)
            .ToListAsync();

        var result = appointments.Select(a => new DailyAppointmentDto
        {
            Id = a.AppointmentId,
            AppointmentDateTime = a.AppointmentDateTime,
            AppointmentEndDateTime = a.AppointmentEndDateTime,
            Status = a.Status,
            Customer = new CustomerSummaryDto
            {
                CustomerUserId = a.CustomerUserId,
                Email = a.Customer.Email,
                FirstName = a.Customer.FName,
                LastName = a.Customer.LName,
                PhoneNumber = a.Customer.PhoneNumber
            },
            Service = a.Service is null ? null : new ServiceSummaryDto
            {
                ServiceId = a.Service.ServiceId,
                ServiceName = a.Service.ServiceName,
                ServiceDescription = a.Service.ServiceDescription,
                ServicePrice = a.Service.ServicePrice,
                ServiceDuration = a.Service.ServiceDuration
            },
            StartTime = a.AppointmentDateTime.ToString("HH:mm:ss"),
            EndTime = a.AppointmentEndDateTime.ToString("HH:mm:ss"),
            PaymentMethod = a.PaymentType?.PaymentTypeName
        }).ToList();

        return Ok(new { appointments = result });
    }

    [HttpDelete("/cancelappointment/{appointmentId:int}")]
    public async Task<IActionResult> CancelAppointment(int appointmentId)
    {
        var appointment = await db.Appointments
            .Include(a => a.Schedule)
            .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId);

        if (appointment is null)
            return NotFound(new { error = "Appointment not found" });

        if (appointment.Schedule is not null)
            appointment.Schedule.Status = "Available";

        appointment.Status = "Cancelled";
        await db.SaveChangesAsync();

        return Ok(new { message = "Appointment cancelled successfully" });
    }
}
