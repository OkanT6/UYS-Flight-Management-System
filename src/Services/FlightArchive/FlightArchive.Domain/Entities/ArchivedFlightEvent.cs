using FlightArchive.Domain.Enums;

namespace FlightArchive.Domain.Entities;

/// <summary>
/// Arşivlenmiş uçuş eventi
/// Kafka'dan gelen her event bu tabloya kaydedilir
/// </summary>
public class ArchivedFlightEvent : BaseEntity
{
    /// <summary>
    /// Orijinal uçuş ID'si
    /// </summary>
    public Guid FlightId { get; set; }

    /// <summary>
    /// Kafka event ID'si
    /// </summary>
    public Guid EventId { get; set; }

    /// <summary>
    /// Event tipi (CREATED, UPDATED, STATUS_CHANGED, CANCELLED, DELETED)
    /// </summary>
    public FlightEventType EventType { get; set; }

    /// <summary>
    /// Tam uçuş kodu (TK1234)
    /// </summary>
    public string FlightCode { get; set; } = null!;

    /// <summary>
    /// Havayolu IATA kodu
    /// </summary>
    public string AirlineIataCode { get; set; } = null!;

    /// <summary>
    /// Uçuş numarası
    /// </summary>
    public string FlightNumber { get; set; } = null!;

    /// <summary>
    /// Uçak tipi kodu
    /// </summary>
    public string? AircraftTypeCode { get; set; }

    /// <summary>
    /// Kalkış istasyonu ICAO kodu
    /// </summary>
    public string OriginIcaoCode { get; set; } = null!;

    /// <summary>
    /// Varış istasyonu ICAO kodu
    /// </summary>
    public string DestinationIcaoCode { get; set; } = null!;

    /// <summary>
    /// Uçuş tarihi
    /// </summary>
    public DateOnly FlightDate { get; set; }

    /// <summary>
    /// Planlanan kalkış saati
    /// </summary>
    public TimeOnly ScheduledDepartureTime { get; set; }

    /// <summary>
    /// Planlanan varış saati
    /// </summary>
    public TimeOnly ScheduledArrivalTime { get; set; }

    /// <summary>
    /// Gerçek kalkış saati
    /// </summary>
    public DateTime? ActualDepartureTime { get; set; }

    /// <summary>
    /// Gerçek varış saati
    /// </summary>
    public DateTime? ActualArrivalTime { get; set; }

    /// <summary>
    /// Uçuş durumu
    /// </summary>
    public string FlightStatus { get; set; } = null!;

    /// <summary>
    /// Önceki durum (STATUS_CHANGED için)
    /// </summary>
    public string? PreviousStatus { get; set; }

    /// <summary>
    /// Değişiklik açıklaması
    /// </summary>
    public string? ChangeDescription { get; set; }

    /// <summary>
    /// İptal sebebi (CANCELLED için)
    /// </summary>
    public string? CancellationReason { get; set; }

    /// <summary>
    /// Uçuş tipi kodu (PAX, CGO, POS)
    /// </summary>
    public string? FlightTypeCode { get; set; }

    /// <summary>
    /// Versiyon numarası
    /// </summary>
    public int Version { get; set; }

    /// <summary>
    /// Event'in oluşturulma zamanı (Kafka'daki)
    /// </summary>
    public DateTime EventTime { get; set; }

    /// <summary>
    /// Arşive eklenme zamanı
    /// </summary>
    public DateTime ArchivedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Tüm event payload'u JSON olarak
    /// </summary>
    public string PayloadJson { get; set; } = null!;

    /// <summary>
    /// Kafka partition
    /// </summary>
    public int? KafkaPartition { get; set; }

    /// <summary>
    /// Kafka offset
    /// </summary>
    public long? KafkaOffset { get; set; }
}
