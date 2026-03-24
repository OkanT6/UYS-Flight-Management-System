using Microsoft.EntityFrameworkCore;
using ReferenceManager.Domain.Entities;
using ReferenceManager.Infrastructure.Data.Seeds;

namespace ReferenceManager.Infrastructure.Data;

/// <summary>
/// Reference Manager veritabanı context'i
/// </summary>
public class ReferenceDbContext : DbContext
{
    public ReferenceDbContext(DbContextOptions<ReferenceDbContext> options) : base(options)
    {
    }

    public DbSet<Airline> Airlines => Set<Airline>();
    public DbSet<Station> Stations => Set<Station>();
    public DbSet<AircraftType> AircraftTypes => Set<AircraftType>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<FlightType> FlightTypes => Set<FlightType>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Entity konfigürasyonlarını uygula
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ReferenceDbContext).Assembly);

        // Seed data
        ReferenceDataSeed.SeedData(modelBuilder);
    }
}