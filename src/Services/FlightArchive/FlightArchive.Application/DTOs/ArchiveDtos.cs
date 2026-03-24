using FlightArchive.Domain.Enums;

namespace FlightArchive.Application.DTOs;

/// <summary>
/// Arşivlenmiş uçuş event DTO
/// </summary>
public class ArchivedFlightEventDto
{
    public Guid Id { get; set; }
    public Guid FlightId { get; set; }
    public Guid EventId { get; set; }
    public string EventType { get; set; } = null!;
    public string FlightCode { get; set; } = null!;
    public string AirlineIataCode { get; set; } = null!;
    public string FlightNumber { get; set; } = null!;
    public string? AircraftTypeCode { get; set; }
    public string OriginIcaoCode { get; set; } = null!;
    public string DestinationIcaoCode { get; set; } = null!;
    public string FlightDate { get; set; } = null!;
    public string ScheduledDepartureTime { get; set; } = null!;
    public string ScheduledArrivalTime { get; set; } = null!;
    public string? ActualDepartureTime { get; set; }
    public string? ActualArrivalTime { get; set; }
    public string FlightStatus { get; set; } = null!;
    public string? PreviousStatus { get; set; }
    public string? ChangeDescription { get; set; }
    public string? CancellationReason { get; set; }
    public int Version { get; set; }
    public DateTime EventTime { get; set; }
    public DateTime ArchivedAt { get; set; }
}

/// <summary>
/// Arşiv listesi DTO
/// </summary>
public class ArchivedFlightEventListDto
{
    public Guid Id { get; set; }
    public Guid FlightId { get; set; }
    public string EventType { get; set; } = null!;
    public string FlightCode { get; set; } = null!;
    public string Route { get; set; } = null!;
    public string FlightDate { get; set; } = null!;
    public string FlightStatus { get; set; } = null!;
    public DateTime EventTime { get; set; }
}

/// <summary>
/// Sayfalı sonuç DTO
/// </summary>
public class PagedResultDto<T>
{
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}

/// <summary>
/// Arşiv istatistikleri DTO
/// </summary>
public class ArchiveStatsDto
{
    public int TotalEvents { get; set; }
    public int CreatedEvents { get; set; }
    public int UpdatedEvents { get; set; }
    public int StatusChangedEvents { get; set; }
    public int CancelledEvents { get; set; }
    public int DeletedEvents { get; set; }
    public string DateRange { get; set; } = null!;
}

/// <summary>
/// Uçuş geçmişi DTO
/// </summary>
public class FlightHistoryDto
{
    public Guid FlightId { get; set; }
    public string FlightCode { get; set; } = null!;
    public List<ArchivedFlightEventDto> Events { get; set; } = new();
}

/// <summary>
/// Filtre DTO
/// </summary>
public class ArchiveFilterDto
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? AirlineIataCode { get; set; }
    public FlightEventType? EventType { get; set; }
    public string? FlightCode { get; set; }
}

/// <summary>
/// API Response wrapper
/// </summary>
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
    public List<string>? Errors { get; set; }

    public static ApiResponse<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Data = data,
        Message = message
    };

    public static ApiResponse<T> Fail(string message, List<string>? errors = null) => new()
    {
        Success = false,
        Message = message,
        Errors = errors
    };
}

public class ApiResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }

    public static ApiResponse Ok(string? message = null) => new() { Success = true, Message = message };
    public static ApiResponse Fail(string message) => new() { Success = false, Message = message };
}
