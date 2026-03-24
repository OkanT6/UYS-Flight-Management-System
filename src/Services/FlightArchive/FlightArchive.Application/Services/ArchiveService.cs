using System.Text;
using AutoMapper;
using FlightArchive.Application.DTOs;
using FlightArchive.Application.Interfaces;
using FlightArchive.Domain.Enums;
using FlightArchive.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace FlightArchive.Application.Services;

/// <summary>
/// Arşiv servis implementasyonu
/// </summary>
public class ArchiveService : IArchiveService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ArchiveService> _logger;

    public ArchiveService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ArchiveService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ArchivedFlightEventDto?> GetByIdAsync(Guid id)
    {
        var entity = await _unitOfWork.Archives.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<ArchivedFlightEventDto>(entity);
    }

    public async Task<FlightHistoryDto?> GetFlightHistoryAsync(Guid flightId)
    {
        var events = await _unitOfWork.Archives.GetByFlightIdAsync(flightId);
        var eventList = events.ToList();

        if (!eventList.Any())
            return null;

        return new FlightHistoryDto
        {
            FlightId = flightId,
            FlightCode = eventList.First().FlightCode,
            Events = _mapper.Map<List<ArchivedFlightEventDto>>(eventList.OrderBy(e => e.EventTime))
        };
    }

    public async Task<PagedResultDto<ArchivedFlightEventListDto>> GetPagedAsync(ArchiveFilterDto filter)
    {
        var (items, totalCount) = await _unitOfWork.Archives.GetPagedAsync(
            filter.PageNumber,
            filter.PageSize,
            filter.StartDate,
            filter.EndDate,
            filter.AirlineIataCode,
            filter.EventType
        );

        return new PagedResultDto<ArchivedFlightEventListDto>
        {
            Items = _mapper.Map<IEnumerable<ArchivedFlightEventListDto>>(items),
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };
    }

    public async Task<IEnumerable<ArchivedFlightEventListDto>> GetByDateRangeAsync(DateOnly startDate, DateOnly endDate)
    {
        var events = await _unitOfWork.Archives.GetByDateRangeAsync(startDate, endDate);
        return _mapper.Map<IEnumerable<ArchivedFlightEventListDto>>(events);
    }

    public async Task<IEnumerable<ArchivedFlightEventListDto>> GetByAirlineAsync(string airlineIataCode, DateOnly? startDate = null, DateOnly? endDate = null)
    {
        var events = await _unitOfWork.Archives.GetByAirlineAsync(airlineIataCode, startDate, endDate);
        return _mapper.Map<IEnumerable<ArchivedFlightEventListDto>>(events);
    }

    public async Task<ArchiveStatsDto> GetStatsAsync(DateOnly startDate, DateOnly endDate)
    {
        var counts = await _unitOfWork.Archives.GetCountByEventTypeAsync(startDate, endDate);
        var totalCount = await _unitOfWork.Archives.GetCountAsync(startDate, endDate);

        return new ArchiveStatsDto
        {
            TotalEvents = totalCount,
            CreatedEvents = counts.GetValueOrDefault(FlightEventType.Created, 0),
            UpdatedEvents = counts.GetValueOrDefault(FlightEventType.Updated, 0),
            StatusChangedEvents = counts.GetValueOrDefault(FlightEventType.StatusChanged, 0),
            CancelledEvents = counts.GetValueOrDefault(FlightEventType.Cancelled, 0),
            DeletedEvents = counts.GetValueOrDefault(FlightEventType.Deleted, 0),
            DateRange = $"{startDate:yyyy-MM-dd} - {endDate:yyyy-MM-dd}"
        };
    }

    public async Task<string> ExportToCsvAsync(DateOnly startDate, DateOnly endDate, string? airlineIataCode = null)
    {
        var events = airlineIataCode != null
            ? await _unitOfWork.Archives.GetByAirlineAsync(airlineIataCode, startDate, endDate)
            : await _unitOfWork.Archives.GetByDateRangeAsync(startDate, endDate);

        var sb = new StringBuilder();

        // Headers
        sb.AppendLine("EventId,EventType,FlightCode,AirlineIataCode,Origin,Destination,FlightDate,FlightStatus,PreviousStatus,EventTime,Version");

        foreach (var e in events)
        {
            sb.AppendLine($"{e.EventId},{e.EventType},{e.FlightCode},{e.AirlineIataCode},{e.OriginIcaoCode},{e.DestinationIcaoCode},{e.FlightDate:yyyy-MM-dd},{e.FlightStatus},{e.PreviousStatus ?? ""},{e.EventTime:yyyy-MM-dd HH:mm:ss},{e.Version}");
        }

        _logger.LogInformation("Exported {Count} archive events to CSV", events.Count());
        return sb.ToString();
    }
}
