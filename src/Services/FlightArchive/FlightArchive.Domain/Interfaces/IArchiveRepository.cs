using FlightArchive.Domain.Entities;
using FlightArchive.Domain.Enums;

namespace FlightArchive.Domain.Interfaces;

/// <summary>
/// Arşiv repository interface
/// </summary>
public interface IArchiveRepository
{
    /// <summary>
    /// Event ekle
    /// </summary>
    Task AddAsync(ArchivedFlightEvent entity);

    /// <summary>
    /// ID ile getir
    /// </summary>
    Task<ArchivedFlightEvent?> GetByIdAsync(Guid id);

    /// <summary>
    /// Uçuş ID'sine göre eventleri getir
    /// </summary>
    Task<IEnumerable<ArchivedFlightEvent>> GetByFlightIdAsync(Guid flightId);

    /// <summary>
    /// Tarih aralığına göre eventleri getir
    /// </summary>
    Task<IEnumerable<ArchivedFlightEvent>> GetByDateRangeAsync(DateOnly startDate, DateOnly endDate);

    /// <summary>
    /// Event tipine göre getir
    /// </summary>
    Task<IEnumerable<ArchivedFlightEvent>> GetByEventTypeAsync(FlightEventType eventType, DateOnly? startDate = null, DateOnly? endDate = null);

    /// <summary>
    /// Havayoluna göre getir
    /// </summary>
    Task<IEnumerable<ArchivedFlightEvent>> GetByAirlineAsync(string airlineIataCode, DateOnly? startDate = null, DateOnly? endDate = null);

    /// <summary>
    /// Sayfalı listeleme
    /// </summary>
    Task<(IEnumerable<ArchivedFlightEvent> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? airlineIataCode = null,
        FlightEventType? eventType = null);

    /// <summary>
    /// İstatistik için event sayısı
    /// </summary>
    Task<int> GetCountAsync(DateOnly? startDate = null, DateOnly? endDate = null);

    /// <summary>
    /// Event tipine göre sayı
    /// </summary>
    Task<Dictionary<FlightEventType, int>> GetCountByEventTypeAsync(DateOnly startDate, DateOnly endDate);
}
