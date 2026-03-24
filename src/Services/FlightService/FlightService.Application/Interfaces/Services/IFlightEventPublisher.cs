using FlightService.Domain.Entities;

namespace FlightService.Application.Interfaces.Services;

/// <summary>
/// Kafka event publisher interface
/// Uçuş olaylarını flight.events topic'ine gönderir
/// </summary>
public interface IFlightEventPublisher
{
    /// <summary>
    /// Uçuş oluşturuldu eventi
    /// </summary>
    Task PublishFlightCreatedAsync(Flight flight);

    /// <summary>
    /// Uçuş güncellendi eventi
    /// </summary>
    Task PublishFlightUpdatedAsync(Flight flight, string? changeDescription = null);

    /// <summary>
    /// Uçuş durumu değişti eventi
    /// </summary>
    Task PublishFlightStatusChangedAsync(Flight flight, string previousStatus, string newStatus);

    /// <summary>
    /// Uçuş iptal edildi eventi
    /// </summary>
    Task PublishFlightCancelledAsync(Flight flight, string? reason = null);

    /// <summary>
    /// Uçuş silindi eventi
    /// </summary>
    Task PublishFlightDeletedAsync(Guid flightId);
}
