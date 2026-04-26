using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharpSlot.Api.Data;

namespace SharpSlot.Api.Controllers;

[ApiController]
public class PaymentMethodsController(AppDbContext db) : ControllerBase
{
    [HttpGet("/payment-methods")]
    public async Task<IActionResult> GetPaymentMethods()
    {
        var methods = await db.PaymentTypes
            .Select(p => new { id = p.PaymentTypeId, name = p.PaymentTypeName })
            .ToListAsync();

        return Ok(new { payment_methods = methods });
    }
}
