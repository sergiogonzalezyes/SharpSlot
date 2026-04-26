using Microsoft.EntityFrameworkCore;
using SharpSlot.Api.Models;

namespace SharpSlot.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Schedule> Schedules => Set<Schedule>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<BarberService> BarberServices => Set<BarberService>();
    public DbSet<PaymentType> PaymentTypes => Set<PaymentType>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<CustomerHistory> CustomerHistories => Set<CustomerHistory>();
    public DbSet<Holiday> Holidays => Set<Holiday>();
    public DbSet<Blacklist> Blacklists => Set<Blacklist>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique indexes
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<User>()
            .HasIndex(u => u.PhoneNumber).IsUnique();

        modelBuilder.Entity<Service>()
            .HasIndex(s => s.ServiceName).IsUnique();
        modelBuilder.Entity<Service>()
            .HasIndex(s => s.ServiceDescription).IsUnique();
        modelBuilder.Entity<Service>()
            .Property(s => s.IsActive).HasDefaultValue(true); 

        // Appointment has two FKs to User — disable cascade on one to avoid cycles
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Customer)
            .WithMany(u => u.AppointmentsAsCustomer)
            .HasForeignKey(a => a.CustomerUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Barber)
            .WithMany(u => u.AppointmentsAsBarber)
            .HasForeignKey(a => a.BarberUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Notification FK to Appointment — restrict to avoid cycles
        modelBuilder.Entity<Notification>()
            .HasOne(n => n.Appointment)
            .WithMany(a => a.Notifications)
            .HasForeignKey(n => n.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        // CustomerHistory FK to Appointment — restrict
        modelBuilder.Entity<CustomerHistory>()
            .HasOne(ch => ch.Appointment)
            .WithMany(a => a.CustomerHistories)
            .HasForeignKey(ch => ch.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
