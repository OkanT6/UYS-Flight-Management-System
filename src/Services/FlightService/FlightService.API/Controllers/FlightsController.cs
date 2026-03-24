using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FlightService.Application.DTOs.Common;
using FlightService.Application.DTOs.Flights;
using FlightService.Application.Interfaces.Services;
using FlightService.Domain.Enums;

namespace FlightService.API.Controllers;

/// <summary>
/// Uçuş yönetimi API
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class FlightsController : ControllerBase
{
    private readonly IFlightService _flightService;
    private readonly ILogger<FlightsController> _logger;

    public FlightsController(IFlightService flightService, ILogger<FlightsController> logger)
    {
        _flightService = flightService;
        _logger = logger;
    }

    #region Sorgulama Endpoint'leri

    /// <summary>
    /// Filtrelenmiş uçuş listesi (sayfalı)
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<FlightListDto>>), 200)]
    public async Task<IActionResult> GetFlights([FromQuery] FlightFilterDto filter)
    {
        var result = await _flightService.GetFilteredAsync(filter);
        return Ok(ApiResponse<PagedResult<FlightListDto>>.Ok(result));
    }

    /// <summary>
    /// ID ile uçuş detayı
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<FlightDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var flight = await _flightService.GetByIdAsync(id);
        if (flight == null)
            return NotFound(ApiResponse.Fail("Uçuş bulunamadı"));

        return Ok(ApiResponse<FlightDto>.Ok(flight));
    }

    /// <summary>
    /// Uçuş numarası ile ara
    /// GET /api/flights/search/TK/1234/2024-02-16
    /// </summary>
    [HttpGet("search/{airlineCode}/{flightNumber}/{date}")]
    [ProducesResponseType(typeof(ApiResponse<FlightDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetByFlightNumber(string airlineCode, string flightNumber, DateOnly date)
    {
        var flight = await _flightService.GetByFlightNumberAsync(airlineCode, flightNumber, date);
        if (flight == null)
            return NotFound(ApiResponse.Fail($"Uçuş bulunamadı: {airlineCode}{flightNumber} - {date}"));

        return Ok(ApiResponse<FlightDto>.Ok(flight));
    }

    /// <summary>
    /// Belirli tarihteki uçuşlar
    /// </summary>
    [HttpGet("date/{date}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FlightListDto>>), 200)]
    public async Task<IActionResult> GetByDate(DateOnly date)
    {
        var flights = await _flightService.GetByDateAsync(date);
        return Ok(ApiResponse<IEnumerable<FlightListDto>>.Ok(flights));
    }

    /// <summary>
    /// Geciken uçuşlar
    /// </summary>
    [HttpGet("delayed")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FlightListDto>>), 200)]
    public async Task<IActionResult> GetDelayed()
    {
        var flights = await _flightService.GetDelayedFlightsAsync();
        return Ok(ApiResponse<IEnumerable<FlightListDto>>.Ok(flights));
    }

    /// <summary>
    /// Havayoluna göre uçuşlar
    /// </summary>
    [HttpGet("airline/{airlineId:guid}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FlightListDto>>), 200)]
    public async Task<IActionResult> GetByAirline(Guid airlineId, [FromQuery] DateOnly? date = null)
    {
        var flights = await _flightService.GetByAirlineAsync(airlineId, date);
        return Ok(ApiResponse<IEnumerable<FlightListDto>>.Ok(flights));
    }

    /// <summary>
    /// İstasyon kalkış uçuşları
    /// </summary>
    [HttpGet("departures/{stationId:guid}/{date}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FlightListDto>>), 200)]
    public async Task<IActionResult> GetDepartures(Guid stationId, DateOnly date)
    {
        var flights = await _flightService.GetDeparturesAsync(stationId, date);
        return Ok(ApiResponse<IEnumerable<FlightListDto>>.Ok(flights));
    }

    /// <summary>
    /// İstasyon varış uçuşları
    /// </summary>
    [HttpGet("arrivals/{stationId:guid}/{date}")]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FlightListDto>>), 200)]
    public async Task<IActionResult> GetArrivals(Guid stationId, DateOnly date)
    {
        var flights = await _flightService.GetArrivalsAsync(stationId, date);
        return Ok(ApiResponse<IEnumerable<FlightListDto>>.Ok(flights));
    }

    #endregion

    #region Komut Endpoint'leri

    /// <summary>
    /// Yeni uçuş oluştur
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Operator")]
    [ProducesResponseType(typeof(ApiResponse<FlightDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    public async Task<IActionResult> Create([FromBody] CreateFlightDto dto)
    {
        var userId = GetCurrentUserId();
        _logger.LogInformation("Creating flight: {FlightNumber} by User: {UserId}", dto.FlightNumber, userId);

        var flight = await _flightService.CreateAsync(dto, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = flight.Id },
            ApiResponse<FlightDto>.Ok(flight, "Uçuş başarıyla oluşturuldu"));
    }

    /// <summary>
    /// Uçuş bilgilerini güncelle
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Operator")]
    [ProducesResponseType(typeof(ApiResponse<FlightDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateFlightDto dto)
    {
        var userId = GetCurrentUserId();
        var flight = await _flightService.UpdateAsync(id, dto, userId);
        return Ok(ApiResponse<FlightDto>.Ok(flight, "Uçuş başarıyla güncellendi"));
    }

    /// <summary>
    /// Uçuş durumunu güncelle
    /// </summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Admin,Operator")]
    [ProducesResponseType(typeof(ApiResponse<FlightDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateFlightStatusDto dto)
    {
        var userId = GetCurrentUserId();
        var flight = await _flightService.UpdateStatusAsync(id, dto, userId);
        return Ok(ApiResponse<FlightDto>.Ok(flight, "Uçuş durumu güncellendi"));
    }

    /// <summary>
    /// Uçuşu iptal et
    /// </summary>
    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = "Admin,Operator")]
    [ProducesResponseType(typeof(ApiResponse<FlightDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelFlightRequest? request = null)
    {
        var userId = GetCurrentUserId();
        var flight = await _flightService.CancelAsync(id, request?.Reason, userId);
        return Ok(ApiResponse<FlightDto>.Ok(flight, "Uçuş iptal edildi"));
    }

    /// <summary>
    /// Uçuşu sil (soft delete)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        await _flightService.DeleteAsync(id, userId);
        return Ok(ApiResponse.Ok("Uçuş başarıyla silindi"));
    }

    /// <summary>
    /// Toplu uçuş import (CSV/XLSX)
    /// </summary>
    [HttpPost("bulk-import")]
    [Authorize(Roles = "Admin,Operator")]
    [ProducesResponseType(typeof(ApiResponse<BulkImportResultDto>), 200)]
    public async Task<IActionResult> BulkImport([FromBody] List<BulkImportFlightDto> flights)
    {
        var userId = GetCurrentUserId();
        var result = await _flightService.BulkImportAsync(flights, userId);
        var message = $"Toplu import tamamlandı: {result.SuccessCount}/{result.TotalRows} başarılı";
        return Ok(ApiResponse<BulkImportResultDto>.Ok(result, message));
    }

    /// <summary>
    /// Toplu durum güncelleme
    /// </summary>
    [HttpPost("bulk-update-status")]
    [Authorize(Roles = "Admin,Operator")]
    [ProducesResponseType(typeof(ApiResponse<int>), 200)]
    public async Task<IActionResult> BulkUpdateStatus([FromBody] BulkUpdateStatusRequest request)
    {
        var userId = GetCurrentUserId();
        var count = await _flightService.BulkUpdateStatusAsync(request.FlightIds, request.NewStatus, userId);
        return Ok(ApiResponse<int>.Ok(count, $"{count} uçuş güncellendi"));
    }

    #endregion

    private Guid? GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
        return Guid.TryParse(claim, out var id) ? id : null;
    }
}

#region Request Models

public class CancelFlightRequest
{
    public string? Reason { get; set; }
}

public class BulkUpdateStatusRequest
{
    public List<Guid> FlightIds { get; set; } = new();
    public FlightStatus NewStatus { get; set; }
}

#endregion
