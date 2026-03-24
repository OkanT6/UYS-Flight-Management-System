using FlightService.Domain.Enums;

namespace FlightService.Application.DTOs.Flights;

/// <summary>
/// Uçuş listesi DTO'su (özet bilgi)
/// GET /api/flights yanıtında liste elemanı olarak kullanılır
/// Sadece liste görünümü için gerekli alanları içerir
/// </summary>
public class FlightListDto
{
    public Guid Id { get; set; }

    /// <summary>
    /// Tam uçuş kodu (örn: TK1234)
    /// </summary>
    public string FullFlightCode { get; set; } = null!;

    public string AirlineIataCode { get; set; } = null!;
    public string AircraftTypeCode { get; set; } = null!;

    #region Rota

    public string OriginIcaoCode { get; set; } = null!;
    public string DestinationIcaoCode { get; set; } = null!;

    /// <summary>
    /// Rota kısa gösterim (örn: LTFM-EGLL)
    /// </summary>
    public string Route => $"{OriginIcaoCode}-{DestinationIcaoCode}";

    #endregion

    #region Zaman

    public DateOnly FlightDate { get; set; }
    public TimeOnly ScheduledDepartureTime { get; set; }
    public TimeOnly ScheduledArrivalTime { get; set; }

    #endregion

    #region Durum

    public FlightStatus FlightStatus { get; set; }
    public string FlightStatusName { get; set; } = null!;

    public string FlightTypeCode { get; set; } = null!;

    #endregion

    #region Gecikme

    public int? DelayMinutes { get; set; }

    /// <summary>
    /// Gecikmeli mi?
    /// </summary>
    public bool IsDelayed => DelayMinutes.HasValue && DelayMinutes > 0;

    #endregion
}
