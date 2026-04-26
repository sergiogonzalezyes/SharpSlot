namespace SharpSlot.Api.DTOs.Schedule;

public class TimeSlotDto
{
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string? Status { get; set; }
}

public class BarberAvailabilityDto
{
    public int BarberId { get; set; }
    public string BarberName { get; set; } = string.Empty;
    public string DayOfWeek { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public string Availability { get; set; } = string.Empty;
}

public class BlockSlotsRequest
{
    public List<BlockSlotItem> Slots { get; set; } = [];
}

public class BlockSlotItem
{
    public string StartTime { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
}
