using FlightService.Domain.Enums;

namespace FlightService.Application.DTOs.Flights;

/// <summary>
/// Uçuş detay DTO'su
/// GET /api/flights/{id} yanıtı olarak kullanılır
/// Tüm bilgileri içerir
/// </summary>
public class FlightDto
{
    public Guid Id { get; set; }

    #region Uçuş Bilgileri

    /// <summary>
    /// Uçuş numarası (rakam kısmı)
    /// </summary>
    public string FlightNumber { get; set; } = null!;

    /// <summary>
    /// Tam uçuş kodu (örn: TK1234)
    /// </summary>
    public string FullFlightCode { get; set; } = null!;

    #endregion

    #region Havayolu

    public Guid AirlineId { get; set; }
    public string AirlineIataCode { get; set; } = null!;
    /// <summary>
    /// Havayolu adı (Redis'ten enrich edilir)
    /// </summary>
    public string? AirlineName { get; set; }

    #endregion

    #region Uçak Tipi

    public Guid AircraftTypeId { get; set; }
    public string AircraftTypeCode { get; set; } = null!;
    /// <summary>
    /// Uçak modeli (Redis'ten enrich edilir)
    /// </summary>
    public string? AircraftModel { get; set; }

    #endregion

    #region Kalkış İstasyonu

    public Guid OriginStationId { get; set; }
    public string OriginIcaoCode { get; set; } = null!;
    public string? OriginIataCode { get; set; }
    public string? OriginName { get; set; }

    #endregion

    #region Varış İstasyonu

    public Guid DestinationStationId { get; set; }
    public string DestinationIcaoCode { get; set; } = null!;
    public string? DestinationIataCode { get; set; }
    public string? DestinationName { get; set; }

    #endregion

    #region Zaman Bilgileri

    public DateOnly FlightDate { get; set; }
    public TimeOnly ScheduledDepartureTime { get; set; }
    public TimeOnly ScheduledArrivalTime { get; set; }
    public DateTime ScheduledDepartureDateTime { get; set; }
    public DateTime ScheduledArrivalDateTime { get; set; }
    public DateTime? EstimatedDepartureTime { get; set; }
    public DateTime? EstimatedArrivalTime { get; set; }
    public DateTime? ActualDepartureTime { get; set; }
    public DateTime? ActualArrivalTime { get; set; }

    #endregion

    #region Durum ve Tip

    public FlightStatus FlightStatus { get; set; }
    public string FlightStatusName { get; set; } = null!;

    public Guid FlightTypeId { get; set; }
    public string FlightTypeCode { get; set; } = null!;
    public string? FlightTypeName { get; set; }

    #endregion

    #region Ek Bilgiler

    public string? Remarks { get; set; }
    public int? DelayMinutes { get; set; }
    public int PlannedDurationMinutes { get; set; }
    public int Version { get; set; }

    #endregion

    #region Audit

    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public Guid? UpdatedBy { get; set; }

    #endregion
}
