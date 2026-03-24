using FlightArchive.Application.DTOs;
using FlightArchive.Domain.Enums;

namespace FlightArchive.Application.Interfaces;

/// <summary>
/// Arşiv servis interface
/// </summary>
public interface IArchiveService
{
    /// <summary>
    /// ID ile event getir
    /// </summary>
    Task<ArchivedFlightEventDto?> GetByIdAsync(Guid id);

    /// <summary>
    /// Uçuş geçmişini getir
    /// </summary>
    Task<FlightHistoryDto?> GetFlightHistoryAsync(Guid flightId);

    /// <summary>
    /// Sayfalı listeleme
    /// </summary>
    Task<PagedResultDto<ArchivedFlightEventListDto>> GetPagedAsync(ArchiveFilterDto filter);

    /// <summary>
    /// Tarih aralığına göre eventleri getir
    /// </summary>
    Task<IEnumerable<ArchivedFlightEventListDto>> GetByDateRangeAsync(DateOnly startDate, DateOnly endDate);

    /// <summary>
    /// Havayoluna göre eventleri getir
    /// </summary>
    Task<IEnumerable<ArchivedFlightEventListDto>> GetByAirlineAsync(string airlineIataCode, DateOnly? startDate = null, DateOnly? endDate = null);

    /// <summary>
    /// İstatistikleri getir
    /// </summary>
    Task<ArchiveStatsDto> GetStatsAsync(DateOnly startDate, DateOnly endDate);

    /// <summary>
    /// CSV export
    /// </summary>
    Task<string> ExportToCsvAsync(DateOnly startDate, DateOnly endDate, string? airlineIataCode = null);
}
