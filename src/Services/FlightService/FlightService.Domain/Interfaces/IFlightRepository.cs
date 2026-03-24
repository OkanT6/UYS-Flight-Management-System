using FlightService.Domain.Entities;
using FlightService.Domain.Enums;

namespace FlightService.Domain.Interfaces;

/// <summary>
/// Flight Repository Interface
/// Flight entity'sine özel sorgular
/// </summary>
public interface IFlightRepository : IRepository<Flight>
{
    /// <summary>
    /// Uçuş numarasına göre getir (benzersiz: havayolu + numara + tarih)
    /// </summary>
    Task<Flight?> GetByFlightNumberAsync(string airlineIataCode, string flightNumber, DateOnly flightDate);

    /// <summary>
    /// Belirli tarihteki tüm uçuşları getir
    /// </summary>
    Task<IEnumerable<Flight>> GetByDateAsync(DateOnly date);

    /// <summary>
    /// Tarih aralığındaki uçuşları getir
    /// </summary>
    Task<IEnumerable<Flight>> GetByDateRangeAsync(DateOnly startDate, DateOnly endDate);

    /// <summary>
    /// Havayoluna göre uçuşları getir
    /// </summary>
    Task<IEnumerable<Flight>> GetByAirlineAsync(Guid airlineId, DateOnly? date = null);

    /// <summary>
    /// İstasyondan kalkan uçuşları getir
    /// </summary>
    Task<IEnumerable<Flight>> GetDeparturesByStationAsync(Guid stationId, DateOnly date);

    /// <summary>
    /// İstasyona inen uçuşları getir
    /// </summary>
    Task<IEnumerable<Flight>> GetArrivalsByStationAsync(Guid stationId, DateOnly date);

    /// <summary>
    /// Duruma göre uçuşları getir
    /// </summary>
    Task<IEnumerable<Flight>> GetByStatusAsync(FlightStatus status, DateOnly? date = null);

    /// <summary>
    /// Geciken uçuşları getir
    /// Kural: STD geçmiş ama henüz kalkmamış (ActualDepartureTime = null)
    /// </summary>
    Task<IEnumerable<Flight>> GetDelayedFlightsAsync();

    /// <summary>
    /// Filtrelenmiş ve sayfalanmış uçuş listesi
    /// </summary>
    Task<(IEnumerable<Flight> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        Guid? airlineId = null,
        Guid? originStationId = null,
        Guid? destinationStationId = null,
        FlightStatus? status = null,
        Guid? flightTypeId = null,
        string? searchTerm = null);

    /// <summary>
    /// Toplu uçuş ekleme (CSV/XLSX import için)
    /// </summary>
    Task<int> BulkInsertAsync(IEnumerable<Flight> flights);

    /// <summary>
    /// Toplu durum güncelleme
    /// </summary>
    Task<int> BulkUpdateStatusAsync(IEnumerable<Guid> flightIds, FlightStatus newStatus, Guid? updatedBy);
}
