namespace SharpSlot.Api.DTOs.Notifications;

public class NotificationDto
{
    public int Id { get; set; }
    public int AppointmentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class MarkAllReadRequest
{
    public List<int> NotificationIds { get; set; } = [];
}
