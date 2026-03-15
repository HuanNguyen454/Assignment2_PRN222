using CareBusiness.Entities;
using Microsoft.EntityFrameworkCore;

namespace CareBusiness;

public class HealthcareDbContext : DbContext
{
    public HealthcareDbContext() { }

    public HealthcareDbContext(DbContextOptions<HealthcareDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    public DbSet<Session> Sessions { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            optionsBuilder.UseSqlServer("Server=DESKTOP-964JU8E;Database=HealthcareDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .Property(u => u.CreatedAt)
            .HasDefaultValueSql("GETDATE()");

        modelBuilder.Entity<Doctor>()
            .HasIndex(d => d.LicenseNumber)
            .IsUnique();
        
        modelBuilder.Entity<Doctor>()
            .Property(d => d.Active)
            .HasDefaultValue(true);

        modelBuilder.Entity<Appointment>()
            .Property(a => a.BookingDate)
            .HasDefaultValueSql("GETDATE()");

        modelBuilder.Entity<Appointment>()
            .Property(a => a.IsCancelled)
            .HasDefaultValue(false);
    }
}
