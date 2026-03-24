using Microsoft.EntityFrameworkCore;
using IdentityService.API.Data.Models.Entities;
using IdentityService.API.Data.Seeds;

namespace IdentityService.API.Data.Context;

public class IdentityDbContext : DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<AppRole> Roles => Set<AppRole>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>(); // 🆕

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ═══════════════════════════════════════════════════════════════════
        // AppUser Konfigürasyonu
        // ═══════════════════════════════════════════════════════════════════
        builder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(u => u.Id);

            // Email iptal edildi 
            //entity.Property(u => u.Email)
            //    .IsRequired()
            //    .HasMaxLength(256);

            //entity.HasIndex(u => u.Email)
            //    .IsUnique();

            entity.Property(u => u.PhoneNumber)
                .IsRequired()
                .HasMaxLength(15);

            entity.HasIndex(u => u.PhoneNumber)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .IsRequired();

            entity.Property(u => u.FullName)
                .IsRequired()
                .HasMaxLength(100);
        });

        // ═══════════════════════════════════════════════════════════════════
        // AppRole Konfigürasyonu
        // ═══════════════════════════════════════════════════════════════════
        builder.Entity<AppRole>(entity =>
        {
            entity.ToTable("Roles");

            entity.HasKey(r => r.Id);

            entity.Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(r => r.Name)
                .IsUnique();

            entity.Property(r => r.Description)
                .HasMaxLength(250);
        });

        // ═══════════════════════════════════════════════════════════════════
        // UserRole Konfigürasyonu
        // ═══════════════════════════════════════════════════════════════════
        builder.Entity<UserRole>(entity =>
        {
            entity.ToTable("UserRoles");

            entity.HasKey(ur => new { ur.UserId, ur.RoleId });

            entity.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => ur.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => ur.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ═══════════════════════════════════════════════════════════════════
        // OtpCode Konfigürasyonu (🆕)
        // ═══════════════════════════════════════════════════════════════════
        builder.Entity<OtpCode>(entity =>
        {
            entity.ToTable("OtpCodes");

            entity.HasKey(o => o.Id);

            entity.Property(o => o.PhoneNumber)
                .IsRequired()
                .HasMaxLength(15);

            entity.Property(o => o.Code)
                .IsRequired()
                .HasMaxLength(6);

            entity.HasIndex(o => new { o.PhoneNumber, o.Code, o.Purpose });

            entity.HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ═══════════════════════════════════════════════════════════════════
        // Seed Data
        // ═══════════════════════════════════════════════════════════════════
        builder.ApplyConfiguration(new RoleSeed());
        builder.ApplyConfiguration(new DefaultUserSeed());
        builder.ApplyConfiguration(new DefaultUserRoleSeed());

    }
}