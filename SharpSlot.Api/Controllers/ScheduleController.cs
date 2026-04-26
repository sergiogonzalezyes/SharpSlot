using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharpSlot.Api.Data;
using SharpSlot.Api.DTOs.Schedule;

namespace SharpSlot.Api.Controllers;

[ApiController]
[Authorize]
public class ScheduleController(AppDbContext db) : ControllerBase
{
    [HttpGet("/schedule/{barberId:int}/available-dates")]
    public async Task<IActionResult> GetAvailableDates(int barberId)
    {
        var dates = await db.Schedules
            .Where(s => s.BarberUserId == barberId && s.Status == "Available")
            .Select(s => s.StartTime.Date)
            .Distinct()
            .OrderBy(d => d)
            .ToListAsync();

        var formatted = dates.Select(d => d.ToString("yyyy-MM-dd")).ToList();
        return Ok(new { available_dates = formatted });
    }

    [HttpGet("/schedule/{barberId:int}/available-time-slots")]
    public async Task<IActionResult> GetAvailableTimeSlots(int barberId, [FromQuery] DateOnly date)
    {
        var dateAsDateTime = date.ToDateTime(TimeOnly.MinValue);
        var slots = await db.Schedules
            .Where(s => s.BarberUserId == barberId && s.StartTime.Date == dateAsDateTime.Date && s.Status == "Available")
            .OrderBy(s => s.StartTime)
            .ToListAsync();

        var result = slots
            .Select((s, i) => new
            {
                key = (i + 1).ToString(),
                value = new TimeSlotDto
                {
                    StartTime = s.StartTime.ToString("HH:mm"),
                    EndTime = s.EndTime.ToString("HH:mm")
                }
            })
            .ToDictionary(x => x.key, x => x.value);

        return Ok(new { available_time_slots = result });
    }

    [HttpGet("/availabletimeslots/{userId:int}/{date}")]
    public async Task<IActionResult> GetAvailableTimeSlotsByDate(int userId, string date)
    {
        if (!DateTime.TryParse(date, out var parsedDate))
            return BadRequest(new { error = "Invalid date format" });

        var slots = await db.Schedules
            .Where(s => s.BarberUserId == userId && s.StartTime.Date == parsedDate.Date && s.Status == "Available")
            .OrderBy(s => s.StartTime)
            .ToListAsync();

        var result = slots
            .Select((s, i) => new
            {
                key = (i + 1).ToString(),
                value = new TimeSlotDto
                {
                    StartTime = s.StartTime.ToString("HH:mm"),
                    EndTime = s.EndTime.ToString("HH:mm"),
                    Status = s.Status
                }
            })
            .ToDictionary(x => x.key, x => x.value);

        return Ok(new { available_time_slots = result });
    }

    [HttpGet("/unavailabletimeslots/{userId:int}/{date}")]
    public async Task<IActionResult> GetUnavailableTimeSlots(int userId, string date)
    {
        if (!DateTime.TryParse(date, out var parsedDate))
            return BadRequest(new { error = "Invalid date format" });

        var slots = await db.Schedules
            .Where(s => s.BarberUserId == userId && s.StartTime.Date == parsedDate.Date && s.Status == "Unavailable")
            .OrderBy(s => s.StartTime)
            .ToListAsync();

        var result = slots
            .Select((s, i) => new
            {
                key = (i + 1).ToString(),
                value = new TimeSlotDto
                {
                    StartTime = s.StartTime.ToString("HH:mm"),
                    EndTime = s.EndTime.ToString("HH:mm"),
                    Status = s.Status
                }
            })
            .ToDictionary(x => x.key, x => x.value);

        return Ok(new { unavailable_time_slots = result });
    }

    [HttpPut("/addBlock/{userId:int}/{date}")]
    public async Task<IActionResult> BlockTimeSlots(int userId, string date, [FromBody] List<BlockSlotItem> slots)
    {
        if (!DateTime.TryParse(date, out var parsedDate))
            return BadRequest(new { error = "Invalid date format" });

        foreach (var slot in slots)
        {
            if (!TimeSpan.TryParse(slot.StartTime, out var start) ||
                !TimeSpan.TryParse(slot.EndTime, out var end))
                continue;

            var startDt = parsedDate.Date + start;
            var endDt = parsedDate.Date + end;

            var schedule = await db.Schedules.FirstOrDefaultAsync(s =>
                s.BarberUserId == userId &&
                s.StartTime == startDt &&
                s.EndTime == endDt);

            if (schedule is not null)
                schedule.Status = "Unavailable";
        }

        await db.SaveChangesAsync();
        return Ok(new { message = "Schedules updated successfully" });
    }

    [HttpGet("/service/{serviceId:int}/availability")]
    public async Task<IActionResult> GetServiceAvailability(int serviceId)
    {
        var service = await db.Services.FindAsync(serviceId);
        if (service is null)
            return NotFound(new { message = "Service not found" });

        var availability = await db.BarberServices
            .Where(bs => bs.ServiceId == serviceId && bs.Status == "Enabled")
            .Join(db.Schedules,
                bs => bs.BarberUserId,
                s => s.BarberUserId,
                (bs, s) => new BarberAvailabilityDto
                {
                    BarberId = bs.BarberUserId,
                    BarberName = bs.Barber.FName + " " + bs.Barber.LName,
                    DayOfWeek = s.StartTime.ToString("yyyy-MM-dd"),
                    StartTime = s.StartTime.ToString("HH:mm"),
                    EndTime = s.EndTime.ToString("HH:mm"),
                    Availability = s.Status
                })
            .ToListAsync();

        return Ok(availability);
    }
}
