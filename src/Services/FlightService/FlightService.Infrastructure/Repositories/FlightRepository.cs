using FlightService.Domain.Entities;
using FlightService.Domain.Enums;
using FlightService.Domain.Interfaces;
using FlightService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FlightService.Infrastructure.Repositories;

/// <summary>
/// Flight Repository implementasyonu
/// Flight entity'sine özel sorgular
/// </summary>
public class FlightRepository : BaseRepository<Flight>, IFlightRepository
{
    public FlightRepository(FlightDbContext context) : base(context)
    {
    }

    public async Task<Flight?> GetByFlightNumberAsync(string airlineIataCode, string flightNumber, DateOnly flightDate)
    {
        return await _dbSet
            .Where(f => f.AirlineIataCode == airlineIataCode.ToUpper() &&
                       f.FlightNumber == flightNumber &&
                       f.FlightDate == flightDate &&
                       f.Status == EntityStatus.Active)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Flight>> GetByDateAsync(DateOnly date)
    {
        return await _dbSet
            .Where(f => f.FlightDate == date && f.Status == EntityStatus.Active)
            .OrderBy(f => f.ScheduledDepartureTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Flight>> GetByDateRangeAsync(DateOnly startDate, DateOnly endDate)
    {
        return await _dbSet
            .Where(f => f.FlightDate >= startDate &&
                       f.FlightDate <= endDate &&
                       f.Status == EntityStatus.Active)
            .OrderBy(f => f.FlightDate)
            .ThenBy(f => f.ScheduledDepartureTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Flight>> GetByAirlineAsync(Guid airlineId, DateOnly? date = null)
    {
        var query = _dbSet
            .Where(f => f.AirlineId == airlineId && f.Status == EntityStatus.Active);

        if (date.HasValue)
            query = query.Where(f => f.FlightDate == date.Value);

        return await query
            .OrderBy(f => f.FlightDate)
            .ThenBy(f => f.ScheduledDepartureTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Flight>> GetDeparturesByStationAsync(Guid stationId, DateOnly date)
    {
        return await _dbSet
            .Where(f => f.OriginStationId == stationId &&
                       f.FlightDate == date &&
                       f.Status == EntityStatus.Active)
            .OrderBy(f => f.ScheduledDepartureTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Flight>> GetArrivalsByStationAsync(Guid stationId, DateOnly date)
    {
        return await _dbSet
            .Where(f => f.DestinationStationId == stationId &&
                       f.FlightDate == date &&
                       f.Status == EntityStatus.Active)
            .OrderBy(f => f.ScheduledArrivalTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Flight>> GetByStatusAsync(FlightStatus status, DateOnly? date = null)
    {
        var query = _dbSet
            .Where(f => f.FlightStatus == status && f.Status == EntityStatus.Active);

        if (date.HasValue)
            query = query.Where(f => f.FlightDate == date.Value);

        return await query
            .OrderBy(f => f.FlightDate)
            .ThenBy(f => f.ScheduledDepartureTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<Flight>> GetDelayedFlightsAsync()
    {
        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var currentTime = TimeOnly.FromDateTime(now);

        return await _dbSet
            .Where(f => f.FlightDate == today &&
                       f.Status == EntityStatus.Active &&
                       (f.FlightStatus == FlightStatus.Scheduled ||
                        f.FlightStatus == FlightStatus.Confirmed ||
                        f.FlightStatus == FlightStatus.Delayed) &&
                       f.ScheduledDepartureTime < currentTime &&
                       f.ActualDepartureTime == null)
            .OrderBy(f => f.ScheduledDepartureTime)
            .ToListAsync();
    }

    public async Task<(IEnumerable<Flight> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        Guid? airlineId = null,
        Guid? originStationId = null,
        Guid? destinationStationId = null,
        FlightStatus? status = null,
        Guid? flightTypeId = null,
        string? searchTerm = null)
    {
        var query = _dbSet.Where(f => f.Status == EntityStatus.Active);

        // Filtreler
        if (startDate.HasValue)
            query = query.Where(f => f.FlightDate >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(f => f.FlightDate <= endDate.Value);

        if (airlineId.HasValue)
            query = query.Where(f => f.AirlineId == airlineId.Value);

        if (originStationId.HasValue)
            query = query.Where(f => f.OriginStationId == originStationId.Value);

        if (destinationStationId.HasValue)
            query = query.Where(f => f.DestinationStationId == destinationStationId.Value);

        if (status.HasValue)
            query = query.Where(f => f.FlightStatus == status.Value);

        if (flightTypeId.HasValue)
            query = query.Where(f => f.FlightTypeId == flightTypeId.Value);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToUpper();
            query = query.Where(f =>
                f.FlightNumber.Contains(term) ||
                f.AirlineIataCode.Contains(term) ||
                f.OriginIcaoCode.Contains(term) ||
                f.DestinationIcaoCode.Contains(term));
        }

        // Toplam sayı
        var totalCount = await query.CountAsync();

        // Sayfalama
        var items = await query
            .OrderBy(f => f.FlightDate)
            .ThenBy(f => f.ScheduledDepartureTime)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<int> BulkInsertAsync(IEnumerable<Flight> flights)
    {
        await _dbSet.AddRangeAsync(flights);
        return await _context.SaveChangesAsync();
    }

    public async Task<int> BulkUpdateStatusAsync(IEnumerable<Guid> flightIds, FlightStatus newStatus, Guid? updatedBy)
    {
        var ids = flightIds.ToList();
        var now = DateTime.UtcNow;

        return await _dbSet
            .Where(f => ids.Contains(f.Id) && f.Status == EntityStatus.Active)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(f => f.FlightStatus, newStatus)
                .SetProperty(f => f.UpdatedAt, now)
                .SetProperty(f => f.UpdatedBy, updatedBy)
                .SetProperty(f => f.Version, f => f.Version + 1));
    }
}
