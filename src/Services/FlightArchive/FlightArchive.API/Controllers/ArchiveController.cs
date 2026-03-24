using System.Text;
using FlightArchive.Application.DTOs;
using FlightArchive.Application.Interfaces;
using FlightArchive.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlightArchive.API.Controllers;

/// <summary>
/// Uçuş arşiv controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ArchiveController : ControllerBase
{
    private readonly IArchiveService _archiveService;
    private readonly ILogger<ArchiveController> _logger;

    public ArchiveController(IArchiveService archiveService, ILogger<ArchiveController> logger)
    {
        _archiveService = archiveService;
        _logger = logger;
    }

    /// <summary>
    /// Arşivlenmiş eventleri sayfalı listele
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<ArchivedFlightEventListDto>>), 200)]
    public async Task<IActionResult> GetPaged([FromQuery] ArchiveFilterDto filter)
    {
        var result = await _archiveService.GetPagedAsync(filter);
        return Ok(ApiResponse<PagedResultDto<ArchivedFlightEventListDto>>.Ok(result));
    }

    /// <summary>
    /// ID ile event detayı getir
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<ArchivedFlightEventDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _archiveService.GetByIdAsync(id);
        if (result == null)
            return NotFound(ApiResponse.Fail("Event bulunamadı"));

        return Ok(ApiResponse<ArchivedFlightEventDto>.Ok(result));
    }

    /// <summary>
    /// Uçuş geçmişini getir (bir uçuşun tüm eventleri)
    /// </summary>
    [HttpGet("flight/{flightId:guid}/history")]
    [ProducesResponseType(typeof(ApiResponse<FlightHistoryDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetFlightHistory(Guid flightId)
    {
        var result = await _archiveService.GetFlightHistoryAsync(flightId);
        if (result == null)
            return NotFound(ApiResponse.Fail("Uçuş geçmişi bulunamadı"));

        return Ok(ApiResponse<FlightHistoryDto>.Ok(result));
    }

    /// <summary>
    /// Tarih aralığına göre eventleri getir
    /// </summary>
    [HttpGet("by-date")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ArchivedFlightEventListDto>>), 200)]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate)
    {
        var result = await _archiveService.GetByDateRangeAsync(startDate, endDate);
        return Ok(ApiResponse<IEnumerable<ArchivedFlightEventListDto>>.Ok(result));
    }

    /// <summary>
    /// Havayoluna göre eventleri getir
    /// </summary>
    [HttpGet("by-airline/{airlineIataCode}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<ArchivedFlightEventListDto>>), 200)]
    public async Task<IActionResult> GetByAirline(
        string airlineIataCode,
        [FromQuery] DateOnly? startDate = null,
        [FromQuery] DateOnly? endDate = null)
    {
        var result = await _archiveService.GetByAirlineAsync(airlineIataCode, startDate, endDate);
        return Ok(ApiResponse<IEnumerable<ArchivedFlightEventListDto>>.Ok(result));
    }

    /// <summary>
    /// Arşiv istatistiklerini getir
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ApiResponse<ArchiveStatsDto>), 200)]
    public async Task<IActionResult> GetStats(
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate)
    {
        var result = await _archiveService.GetStatsAsync(startDate, endDate);
        return Ok(ApiResponse<ArchiveStatsDto>.Ok(result));
    }

    /// <summary>
    /// CSV olarak dışa aktar
    /// </summary>
    [HttpGet("export/csv")]
    [ProducesResponseType(typeof(FileContentResult), 200)]
    public async Task<IActionResult> ExportCsv(
        [FromQuery] DateOnly startDate,
        [FromQuery] DateOnly endDate,
        [FromQuery] string? airlineIataCode = null)
    {
        var csv = await _archiveService.ExportToCsvAsync(startDate, endDate, airlineIataCode);
        var bytes = Encoding.UTF8.GetBytes(csv);
        var fileName = $"flight_archive_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.csv";

        return File(bytes, "text/csv", fileName);
    }
}
