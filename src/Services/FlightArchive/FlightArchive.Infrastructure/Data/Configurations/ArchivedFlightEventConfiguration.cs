using FlightArchive.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlightArchive.Infrastructure.Data.Configurations;

/// <summary>
/// ArchivedFlightEvent entity configuration
/// </summary>
public class ArchivedFlightEventConfiguration : IEntityTypeConfiguration<ArchivedFlightEvent>
{
    public void Configure(EntityTypeBuilder<ArchivedFlightEvent> builder)
    {
        builder.ToTable("archived_flight_events");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id");

        builder.Property(e => e.FlightId)
            .HasColumnName("flight_id")
            .IsRequired();

        builder.Property(e => e.EventId)
            .HasColumnName("event_id")
            .IsRequired();

        builder.Property(e => e.EventType)
            .HasColumnName("event_type")
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(e => e.FlightCode)
            .HasColumnName("flight_code")
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(e => e.AirlineIataCode)
            .HasColumnName("airline_iata_code")
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(e => e.FlightNumber)
            .HasColumnName("flight_number")
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(e => e.AircraftTypeCode)
            .HasColumnName("aircraft_type_code")
            .HasMaxLength(10);

        builder.Property(e => e.OriginIcaoCode)
            .HasColumnName("origin_icao_code")
            .IsRequired()
            .HasMaxLength(4);

        builder.Property(e => e.DestinationIcaoCode)
            .HasColumnName("destination_icao_code")
            .IsRequired()
            .HasMaxLength(4);

        builder.Property(e => e.FlightDate)
            .HasColumnName("flight_date")
            .IsRequired();

        builder.Property(e => e.ScheduledDepartureTime)
            .HasColumnName("scheduled_departure_time")
            .IsRequired();

        builder.Property(e => e.ScheduledArrivalTime)
            .HasColumnName("scheduled_arrival_time")
            .IsRequired();

        builder.Property(e => e.ActualDepartureTime)
            .HasColumnName("actual_departure_time");

        builder.Property(e => e.ActualArrivalTime)
            .HasColumnName("actual_arrival_time");

        builder.Property(e => e.FlightStatus)
            .HasColumnName("flight_status")
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(e => e.PreviousStatus)
            .HasColumnName("previous_status")
            .HasMaxLength(20);

        builder.Property(e => e.ChangeDescription)
            .HasColumnName("change_description")
            .HasMaxLength(500);

        builder.Property(e => e.CancellationReason)
            .HasColumnName("cancellation_reason")
            .HasMaxLength(500);

        builder.Property(e => e.FlightTypeCode)
            .HasColumnName("flight_type_code")
            .HasMaxLength(10);

        builder.Property(e => e.Version)
            .HasColumnName("version")
            .IsRequired();

        builder.Property(e => e.EventTime)
            .HasColumnName("event_time")
            .IsRequired();

        builder.Property(e => e.ArchivedAt)
            .HasColumnName("archived_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(e => e.PayloadJson)
            .HasColumnName("payload_json")
            .IsRequired()
            .HasColumnType("jsonb");

        builder.Property(e => e.KafkaPartition)
            .HasColumnName("kafka_partition");

        builder.Property(e => e.KafkaOffset)
            .HasColumnName("kafka_offset");

        // Indexes for fast queries
        builder.HasIndex(e => e.FlightId).HasDatabaseName("ix_archived_flight_events_flight_id");
        builder.HasIndex(e => e.EventType).HasDatabaseName("ix_archived_flight_events_event_type");
        builder.HasIndex(e => e.FlightDate).HasDatabaseName("ix_archived_flight_events_flight_date");
        builder.HasIndex(e => e.AirlineIataCode).HasDatabaseName("ix_archived_flight_events_airline");
        builder.HasIndex(e => e.EventTime).HasDatabaseName("ix_archived_flight_events_event_time");
        builder.HasIndex(e => new { e.FlightDate, e.AirlineIataCode }).HasDatabaseName("ix_archived_flight_events_date_airline");
    }
}
