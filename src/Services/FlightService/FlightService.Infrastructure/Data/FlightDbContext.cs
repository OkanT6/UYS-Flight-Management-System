using FlightService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FlightService.Infrastructure.Data;

/// <summary>
/// Flight veritabanı context'i
/// MySQL veritabanı bağlantısı (Port 3308 - flight_db)
/// </summary>
public class FlightDbContext : DbContext
{
    public FlightDbContext(DbContextOptions<FlightDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Uçuşlar tablosu
    /// </summary>
    public DbSet<Flight> Flights { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Entity konfigürasyonlarını uygula
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FlightDbContext).Assembly);
    }
}
