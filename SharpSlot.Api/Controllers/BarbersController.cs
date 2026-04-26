using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharpSlot.Api.Data;
using SharpSlot.Api.DTOs.Barbers;

namespace SharpSlot.Api.Controllers;

[ApiController]
[Authorize]
public class BarbersController(AppDbContext db) : ControllerBase
{
    [HttpGet("/barber_crud")]
    public async Task<IActionResult> GetBarbers()
    {
        var barbers = await db.Users
            .Where(u => u.UserType == "barber" || u.UserType == "admin")
            .Include(u => u.BarberServices)
                .ThenInclude(bs => bs.Service)
            .ToListAsync();

        var result = barbers.ToDictionary(
            u => u.UserId.ToString(),
            u => new BarberDto
            {
                UserId = u.UserId,
                FName = u.FName,
                LName = u.LName,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Services = u.BarberServices
                    .Where(bs => bs.Service is not null)
                    .Select(bs => new BarberServiceDto
                    {
                        ServiceId = bs.Service!.ServiceId,
                        ServiceName = bs.Service.ServiceName,
                        ServiceDescription = bs.Service.ServiceDescription,
                        ServicePrice = bs.Service.ServicePrice,
                        ServiceDuration = bs.Service.ServiceDuration,
                        Status = bs.Status
                    })
                    .ToList()
            });

        return Ok(result);
    }

    [HttpPut("/barber_crud/{userId:int}/services/{serviceId:int}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> ToggleBarberService(int userId, int serviceId)
    {
        var barberService = await db.BarberServices
            .FirstOrDefaultAsync(bs => bs.BarberUserId == userId && bs.ServiceId == serviceId);

        if (barberService is null)
            return NotFound(new { message = "Service not found" });

        barberService.Status = barberService.Status == "Enabled" ? "Disabled" : "Enabled";
        await db.SaveChangesAsync();

        return Ok(new { message = "Service status updated successfully", status = barberService.Status });
    }
}
