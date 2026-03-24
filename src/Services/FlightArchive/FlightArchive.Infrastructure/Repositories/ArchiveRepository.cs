using FlightArchive.Domain.Entities;
using FlightArchive.Domain.Enums;
using FlightArchive.Domain.Interfaces;
using FlightArchive.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FlightArchive.Infrastructure.Repositories;

/// <summary>
/// Arşiv repository implementasyonu
/// </summary>
public class ArchiveRepository : IArchiveRepository
{
    private readonly ArchiveDbContext _context;

    public ArchiveRepository(ArchiveDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(ArchivedFlightEvent entity)
    {
        await _context.ArchivedFlightEvents.AddAsync(entity);
    }

    public async Task<ArchivedFlightEvent?> GetByIdAsync(Guid id)
    {
        return await _context.ArchivedFlightEvents.FindAsync(id);
    }

    public async Task<IEnumerable<ArchivedFlightEvent>> GetByFlightIdAsync(Guid flightId)
    {
        return await _context.ArchivedFlightEvents
            .Where(e => e.FlightId == flightId)
            .OrderByDescending(e => e.EventTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<ArchivedFlightEvent>> GetByDateRangeAsync(DateOnly startDate, DateOnly endDate)
    {
        return await _context.ArchivedFlightEvents
            .Where(e => e.FlightDate >= startDate && e.FlightDate <= endDate)
            .OrderByDescending(e => e.EventTime)
            .ToListAsync();
    }

    public async Task<IEnumerable<ArchivedFlightEvent>> GetByEventTypeAsync(FlightEventType eventType, DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var query = _context.ArchivedFlightEvents.Where(e => e.EventType == eventType);

        if (startDate.HasValue)
            query = query.Where(e => e.FlightDate >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(e => e.FlightDate <= endDate.Value);

        return await query.OrderByDescending(e => e.EventTime).ToListAsync();
    }

    public async Task<IEnumerable<ArchivedFlightEvent>> GetByAirlineAsync(string airlineIataCode, DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var query = _context.ArchivedFlightEvents
            .Where(e => e.AirlineIataCode == airlineIataCode.ToUpperInvariant());

        if (startDate.HasValue)
            query = query.Where(e => e.FlightDate >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(e => e.FlightDate <= endDate.Value);

        return await query.OrderByDescending(e => e.EventTime).ToListAsync();
    }

    public async Task<(IEnumerable<ArchivedFlightEvent> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        DateOnly? startDate = null,
        DateOnly? endDate = null,
        string? airlineIataCode = null,
        FlightEventType? eventType = null)
    {
        var query = _context.ArchivedFlightEvents.AsQueryable();

        if (startDate.HasValue)
            query = query.Where(e => e.FlightDate >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(e => e.FlightDate <= endDate.Value);
        if (!string.IsNullOrWhiteSpace(airlineIataCode))
            query = query.Where(e => e.AirlineIataCode == airlineIataCode.ToUpperInvariant());
        if (eventType.HasValue)
            query = query.Where(e => e.EventType == eventType.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(e => e.EventTime)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<int> GetCountAsync(DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var query = _context.ArchivedFlightEvents.AsQueryable();

        if (startDate.HasValue)
            query = query.Where(e => e.FlightDate >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(e => e.FlightDate <= endDate.Value);

        return await query.CountAsync();
    }

    public async Task<Dictionary<FlightEventType, int>> GetCountByEventTypeAsync(DateOnly startDate, DateOnly endDate)
    {
        return await _context.ArchivedFlightEvents
            .Where(e => e.FlightDate >= startDate && e.FlightDate <= endDate)
            .GroupBy(e => e.EventType)
            .Select(g => new { EventType = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.EventType, x => x.Count);
    }
}
