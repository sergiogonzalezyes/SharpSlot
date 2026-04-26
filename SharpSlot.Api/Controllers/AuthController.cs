using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SharpSlot.Api.Data;
using SharpSlot.Api.DTOs.Auth;
using SharpSlot.Api.Models;

namespace SharpSlot.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(AppDbContext db, IConfiguration config) : ControllerBase
{
    [HttpPost("/login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            return Unauthorized(new { success = false, message = "Invalid credentials" });

        var token = GenerateJwtToken(user);

        return Ok(new LoginResponse
        {
            Success = true,
            Token = token,
            User = MapToDto(user)
        });
    }

    [HttpPost("/register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (await db.Users.AnyAsync(u => u.Username == request.Username))
            return BadRequest(new { success = false, message = "Username already exists" });

        var user = new User
        {
            Username = request.Username,
            Password = BCrypt.Net.BCrypt.HashPassword(request.Password),
            FName = request.FirstName,
            LName = request.LastName,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            UserType = "customer"
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return Ok(new { success = true, message = "User registered successfully" });
    }

    [HttpPut("/update-profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
        if (user is null)
            return NotFound(new { success = false, message = "User not found" });

        user.FName = request.FirstName;
        user.LName = request.LastName;
        user.Email = request.Email;
        user.PhoneNumber = request.PhoneNumber;

        await db.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            user = new
            {
                username = user.Username,
                firstName = user.FName,
                lastName = user.LName,
                email = user.Email,
                phoneNumber = user.PhoneNumber
            }
        });
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
            config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is not configured.")));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.UserType)
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UserDto MapToDto(User user) => new()
    {
        UserId = user.UserId,
        Username = user.Username,
        Role = user.UserType,
        FirstName = user.FName,
        LastName = user.LName,
        Email = user.Email,
        Phone = user.PhoneNumber
    };
}
