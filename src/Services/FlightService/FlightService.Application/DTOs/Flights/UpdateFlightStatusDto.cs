using FlightService.Domain.Enums;

namespace FlightService.Application.DTOs.Flights;

/// <summary>
/// Uçuş durumu güncelleme DTO'su
/// PATCH /api/flights/{id}/status body'si olarak kullanılır
/// </summary>
public class UpdateFlightStatusDto
{
    /// <summary>
    /// Yeni durum
    /// Geçerli geçişler:
    /// - Scheduled → Confirmed, Delayed, Cancelled
    /// - Confirmed → Delayed, Departed, Cancelled
    /// - Delayed → Departed, Cancelled
    /// - Departed → InFlight, Landed
    /// - InFlight → Landed
    /// - Landed → Completed
    /// </summary>
    public FlightStatus NewStatus { get; set; }

    /// <summary>
    /// Gerçek kalkış zamanı (ATD)
    /// Departed durumuna geçişte zorunlu
    /// </summary>
    public DateTime? ActualDepartureTime { get; set; }

    /// <summary>
    /// Gerçek varış zamanı (ATA)
    /// Landed durumuna geçişte zorunlu
    /// </summary>
    public DateTime? ActualArrivalTime { get; set; }

    /// <summary>
    /// Açıklama
    /// İptal nedeni, gecikme açıklaması vb.
    /// </summary>
    public string? Remarks { get; set; }
}
