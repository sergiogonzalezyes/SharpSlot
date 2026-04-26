using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharpSlot.Api.Data;
using SharpSlot.Api.DTOs.Services;
using SharpSlot.Api.Models;

namespace SharpSlot.Api.Controllers;

[ApiController]
public class ServicesController(AppDbContext db) : ControllerBase
{
    [HttpGet("/services")]
    public async Task<IActionResult> GetAllServices()
    {
        var services = await db.Services
            .Where(s => s.IsActive)
            .Select(s => new ServiceDto
            {
                ServiceId = s.ServiceId,
                ServiceName = s.ServiceName,
                ServiceDescription = s.ServiceDescription,
                ServicePrice = s.ServicePrice,
                ServiceDuration = s.ServiceDuration,
                ServiceIsActive = s.IsActive
            })
            .ToListAsync();

        return Ok(new { services });
    }

    [HttpGet("/services/admin")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> GetAllServicesAdmin()
    {
        var services = await db.Services
            .Select(s => new ServiceDto
            {
                ServiceId = s.ServiceId,
                ServiceName = s.ServiceName,
                ServiceDescription = s.ServiceDescription,
                ServicePrice = s.ServicePrice,
                ServiceDuration = s.ServiceDuration,
                ServiceIsActive = s.IsActive
            })
            .ToListAsync();

        return Ok(new { services });
    }

    [HttpGet("/services/{userId:int}")]
    public async Task<IActionResult> GetBarberServices(int userId)
    {
        var services = await db.BarberServices
            .Where(bs => bs.BarberUserId == userId && bs.Status == "Enabled" && bs.Service != null && bs.Service.IsActive)
            .Select(bs => new ServiceDto
            {
                ServiceId = bs.Service!.ServiceId,
                ServiceName = bs.Service.ServiceName,
                ServiceDescription = bs.Service.ServiceDescription,
                ServicePrice = bs.Service.ServicePrice,
                ServiceDuration = bs.Service.ServiceDuration
            })
            .ToListAsync();

        return Ok(new { services });
    }

    [HttpPost("/addservice")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> AddService([FromBody] AddServiceRequest request)
    {
        var service = new Service
        {
            ServiceName = request.ServiceName,
            ServiceDescription = request.ServiceDescription,
            ServicePrice = request.ServicePrice,
            ServiceDuration = request.ServiceDuration
        };

        db.Services.Add(service);
        await db.SaveChangesAsync();

        // Auto-create BarberService records for all barbers and admins
        var staffIds = await db.Users
            .Where(u => u.UserType == "barber" || u.UserType == "admin")
            .Select(u => u.UserId)
            .ToListAsync();

        var barberServices = staffIds.Select(id => new BarberService
        {
            BarberUserId = id,
            ServiceId = service.ServiceId,
            Status = "Disabled"
        });

        db.BarberServices.AddRange(barberServices);
        await db.SaveChangesAsync();

        return CreatedAtAction(null, new { message = "Service added successfully" });
    }

    [HttpPut("/updateservice/{serviceId:int}")]
    [Authorize]
    public async Task<IActionResult> UpdateService(int serviceId, [FromBody] AddServiceRequest request)
    {
        var service = await db.Services.FindAsync(serviceId);
        if (service is null)
            return NotFound(new { success = false, message = "Service not found" });

        service.ServiceName = request.ServiceName;
        service.ServiceDescription = request.ServiceDescription;
        service.ServicePrice = request.ServicePrice;
        service.ServiceDuration = request.ServiceDuration;

        await db.SaveChangesAsync();

        return Ok(new { success = true, message = "Service updated successfully" });
    }

    [HttpDelete("/services/{serviceId:int}/{userId:int}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> DeleteService(int serviceId, int userId)
    {
        var user = await db.Users.FindAsync(userId);
        if (user is null)
            return NotFound(new { message = "User/Service not found" });

        if (user.UserType != "admin")
            return StatusCode(403, new { message = "User role not supported for service deletion" });

        var service = await db.Services.FindAsync(serviceId);
        if (service is null)
            return NotFound(new { message = "User/Service not found" });

        service.IsActive = false;

        await db.SaveChangesAsync();

        return Ok(new { message = "Service deleted successfully" });
    }



    [HttpPut("/services/enable/{serviceId:int}/{userId:int}")]
    [Authorize(Roles = "admin")]
    public async Task<IActionResult> EnableService(int serviceId, int userId)
    {
        var user = await db.Users.FindAsync(userId);
        if (user is null)
            return NotFound(new { message = "User/Service not found" });

        if (user.UserType != "admin")
            return StatusCode(403, new { message = "User role not supported for service deletion" });

        var service = await db.Services.FindAsync(serviceId);
        if (service is null)
            return NotFound(new { message = "User/Service not found" });

        service.IsActive = true;

        await db.SaveChangesAsync();

        return Ok(new { message = "Service enabled successfully" });
    }



    [HttpPut("/services/disable/{serviceId:int}/{userId:int}")]
    [Authorize]
    public async Task<IActionResult> ToggleBarberServiceStatus(int serviceId, int userId)
    {
        var barberService = await db.BarberServices
            .FirstOrDefaultAsync(bs => bs.ServiceId == serviceId && bs.BarberUserId == userId);

        if (barberService is null)
            return NotFound(new { message = "Service not found or already disabled" });

        barberService.Status = barberService.Status == "Enabled" ? "Disabled" : "Enabled";
        await db.SaveChangesAsync();

        return Ok(new { message = "Service status updated successfully", status = barberService.Status });
    }
}
