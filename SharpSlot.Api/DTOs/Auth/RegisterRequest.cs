using System.ComponentModel.DataAnnotations;

namespace SharpSlot.Api.DTOs.Auth;

public class RegisterRequest
{
    [Required]
    [MaxLength(15)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(25)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string PhoneNumber { get; set; } = string.Empty;
}
