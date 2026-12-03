// Data/GymDbContext.cs
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Data;

public class GymDbContext : DbContext
{
    public GymDbContext(DbContextOptions<GymDbContext> options) : base(options) { }

    public DbSet<Member> Members => Set<Member>();
    public DbSet<MembershipPlan> MembershipPlans => Set<MembershipPlan>();
    public DbSet<Attendance> Attendance => Set<Attendance>();
    public DbSet<Trainer> Trainers => Set<Trainer>();
    public DbSet<Equipment> Equipment => Set<Equipment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(e =>
        {
            e.HasIndex(m => m.Email).IsUnique();               // FR-26 (emails are saved in lowercase)
            e.Property(m => m.Name).IsRequired().HasMaxLength(100);
            e.Property(m => m.Email).IsRequired().HasMaxLength(150);
            e.Property(m => m.Phone).IsRequired().HasMaxLength(20);

            // Restrict: a plan that is assigned to a member cannot be deleted (FR-39)
            e.HasOne(m => m.MembershipPlan)
             .WithMany()
             .HasForeignKey(m => m.MembershipPlanId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<MembershipPlan>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(100);
            e.Property(p => p.Price).HasPrecision(10, 2);
        });

        modelBuilder.Entity<Attendance>(e =>
        {
            e.ToTable("Attendance", table => table.HasCheckConstraint(
                "CK_Attendance_CheckOutAfterCheckIn",
                "\"CheckOutTime\" IS NULL OR \"CheckOutTime\" > \"CheckInTime\""));
            e.Property(a => a.CheckInTime).IsRequired().HasColumnType("timestamp with time zone");
            e.Property(a => a.CheckOutTime).HasColumnType("timestamp with time zone");
            e.HasOne(a => a.Member)
             .WithMany()
             .HasForeignKey(a => a.MemberId)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(a => a.MemberId)
             .IsUnique()
             .HasDatabaseName("IX_Attendance_MemberId_Active")
             .HasFilter("\"CheckOutTime\" IS NULL");
        });

        modelBuilder.Entity<Trainer>(e =>
        {
            e.Property(t => t.Name).IsRequired().HasMaxLength(100);
            e.Property(t => t.Specialty).IsRequired().HasMaxLength(100);
            e.Property(t => t.Phone).IsRequired().HasMaxLength(20);
            e.HasIndex(t => new { t.Name, t.Phone }).IsUnique();
        });
        modelBuilder.Entity<Equipment>(e =>
        {
            e.ToTable("Equipment", table => table.HasCheckConstraint(
                "CK_Equipment_QuantityPositive", "\"Quantity\" > 0"));
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.Property(x => x.Status).IsRequired().HasMaxLength(30);
            e.Property(x => x.NextMaintenanceDate).HasColumnType("timestamp with time zone");
            e.HasIndex(x => x.Name).IsUnique();
        });

    }
}