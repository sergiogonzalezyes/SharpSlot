using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SharpSlot.Api.Models;

public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int UserId { get; set; }

    [Required]
    [MaxLength(15)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(70)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string FName { get; set; } = string.Empty;

    [Required]
    [MaxLength(15)]
    public string LName { get; set; } = string.Empty;

    [MaxLength(15)]
    public string UserType { get; set; } = "customer";

    [Required]
    [MaxLength(25)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    public string PhoneNumber { get; set; } = string.Empty;

    // Navigation properties
    public ICollection<Schedule> Schedules { get; set; } = [];
    public ICollection<Appointment> AppointmentsAsCustomer { get; set; } = [];
    public ICollection<Appointment> AppointmentsAsBarber { get; set; } = [];
    public ICollection<Notification> Notifications { get; set; } = [];
    public ICollection<CustomerHistory> Histories { get; set; } = [];
    public ICollection<Holiday> Holidays { get; set; } = [];
    public ICollection<Blacklist> BlacklistEntries { get; set; } = [];
    public ICollection<BarberService> BarberServices { get; set; } = [];
}
