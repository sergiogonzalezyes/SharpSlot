using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharpSlot.Api.Data;
using SharpSlot.Api.DTOs.Notifications;

namespace SharpSlot.Api.Controllers;

[ApiController]
[Authorize]
public class NotificationsController(AppDbContext db) : ControllerBase
{
    [HttpGet("/notifications/{userId:int}")]
    public async Task<IActionResult> GetNotifications(int userId)
    {
        var user = await db.Users.FindAsync(userId);
        if (user is null)
            return NotFound(new { message = "User not found" });

        var notifications = await db.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.NotificationDateTime)
            .Select(n => new NotificationDto
            {
                Id = n.NotificationId,
                AppointmentId = n.AppointmentId,
                Title = n.NotificationType,
                Content = n.Message,
                CreatedAt = n.NotificationDateTime,
                Status = n.NotificationStatus
            })
            .ToListAsync();

        return Ok(new { notifications });
    }

    [HttpPut("/mark-as-read/{notificationId:int}")]
    public async Task<IActionResult> MarkAsRead(int notificationId)
    {
        var notification = await db.Notifications.FindAsync(notificationId);
        if (notification is null)
            return NotFound(new { message = "Notification not found." });

        notification.NotificationStatus = "Read";
        await db.SaveChangesAsync();

        return Ok(new { message = "Notification marked as read." });
    }

    [HttpPut("/mark-all-as-read")]
    public async Task<IActionResult> MarkAllAsRead([FromBody] MarkAllReadRequest request)
    {
        var notifications = await db.Notifications
            .Where(n => request.NotificationIds.Contains(n.NotificationId))
            .ToListAsync();

        foreach (var n in notifications)
            n.NotificationStatus = "Read";

        await db.SaveChangesAsync();

        return Ok(new { success = true });
    }
}
