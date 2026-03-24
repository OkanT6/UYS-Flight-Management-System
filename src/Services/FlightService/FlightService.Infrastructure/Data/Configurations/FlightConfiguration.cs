using FlightService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightService.Infrastructure.Data.Configurations;

/// <summary>
/// Flight entity EF Core konfigürasyonu
/// Tablo yapısı, indeksler ve kısıtlamalar burada tanımlanır
/// </summary>
public class FlightConfiguration : IEntityTypeConfiguration<Flight>
{
    public void Configure(EntityTypeBuilder<Flight> builder)
    {
        // Tablo adı
        builder.ToTable("Flights");

        // Primary Key
        builder.HasKey(e => e.Id);

        #region Uçuş Bilgileri

        builder.Property(e => e.FlightNumber)
            .IsRequired()
            .HasMaxLength(4);

        builder.Property(e => e.AirlineIataCode)
            .IsRequired()
            .HasMaxLength(2);

        builder.Property(e => e.AircraftTypeCode)
            .IsRequired()
            .HasMaxLength(4);

        #endregion

        #region Rota Bilgileri

        builder.Property(e => e.OriginIcaoCode)
            .IsRequired()
            .HasMaxLength(4);

        builder.Property(e => e.DestinationIcaoCode)
            .IsRequired()
            .HasMaxLength(4);

        #endregion

        #region Zaman Bilgileri

        builder.Property(e => e.FlightDate)
            .IsRequired();

        builder.Property(e => e.ScheduledDepartureTime)
            .IsRequired();

        builder.Property(e => e.ScheduledArrivalTime)
            .IsRequired();

        #endregion

        #region Durum ve Tip

        builder.Property(e => e.FlightStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(e => e.FlightTypeCode)
            .IsRequired()
            .HasMaxLength(10);

        #endregion

        #region Ek Bilgiler

        builder.Property(e => e.Remarks)
            .HasMaxLength(500);

        // Optimistic Locking için
        builder.Property(e => e.Version)
            .IsRequired()
            .IsConcurrencyToken();

        #endregion

        #region Base Entity

        builder.Property(e => e.Status)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(e => e.CreatedAt)
            .IsRequired();

        #endregion

        #region Computed Properties - Veritabanına kaydedilmez

        builder.Ignore(e => e.FullFlightCode);
        builder.Ignore(e => e.ScheduledDepartureDateTime);
        builder.Ignore(e => e.ScheduledArrivalDateTime);
        builder.Ignore(e => e.DelayMinutes);
        builder.Ignore(e => e.PlannedDurationMinutes);

        #endregion

        #region İndeksler

        // Benzersiz: Havayolu + Uçuş No + Tarih
        builder.HasIndex(e => new { e.AirlineIataCode, e.FlightNumber, e.FlightDate })
            .IsUnique()
            .HasDatabaseName("IX_Flights_FlightNumber_Date");

        // Tarihe göre arama
        builder.HasIndex(e => e.FlightDate)
            .HasDatabaseName("IX_Flights_FlightDate");

        // Havayoluna göre arama
        builder.HasIndex(e => e.AirlineId)
            .HasDatabaseName("IX_Flights_AirlineId");

        // Kalkış istasyonu + tarih
        builder.HasIndex(e => new { e.OriginStationId, e.FlightDate })
            .HasDatabaseName("IX_Flights_Origin_Date");

        // Varış istasyonu + tarih
        builder.HasIndex(e => new { e.DestinationStationId, e.FlightDate })
            .HasDatabaseName("IX_Flights_Destination_Date");

        // Durum + tarih (geciken uçuşlar için)
        builder.HasIndex(e => new { e.FlightStatus, e.FlightDate })
            .HasDatabaseName("IX_Flights_Status_Date");

        // Soft delete filtresi için
        builder.HasIndex(e => e.Status)
            .HasDatabaseName("IX_Flights_Status");

        #endregion
    }
}
