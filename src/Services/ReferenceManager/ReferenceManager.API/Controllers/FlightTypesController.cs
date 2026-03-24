using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReferenceManager.Application.DTOs.Common;
using ReferenceManager.Application.DTOs.FlightTypes;
using ReferenceManager.Application.Interfaces.Services;

namespace ReferenceManager.API.Controllers;

/// <summary>
/// Uçuş tipi API endpoint'leri
/// Not: FlightType genelde seed data olarak gelir, CRUD işlemleri sınırlıdır
/// </summary>
[ApiController]
[Route("api/flight-types")]
[Produces("application/json")]
public class FlightTypesController : ControllerBase
{
    private readonly IFlightTypeService _flightTypeService;
    private readonly ILogger<FlightTypesController> _logger;

    public FlightTypesController(IFlightTypeService flightTypeService, ILogger<FlightTypesController> logger)
    {
        _flightTypeService = flightTypeService;
        _logger = logger;
    }

    /// <summary>
    /// Tüm uçuş tiplerini listeler (cache destekli)
    /// </summary>
    /// <remarks>
    /// Uçuş tipleri sabit referans verileridir:
    /// - PAX: Yolcu uçuşu
    /// - CGO: Kargo uçuşu
    /// - POS: Positioning/Ferry uçuşu
    /// </remarks>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<FlightTypeListDto>>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var flightTypes = await _flightTypeService.GetAllActiveAsync();
        return Ok(ApiResponse<IEnumerable<FlightTypeListDto>>.Ok(flightTypes));
    }

    /// <summary>
    /// ID ile uçuş tipi getir
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<FlightTypeDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var flightType = await _flightTypeService.GetByIdAsync(id);
        if (flightType == null)
            return NotFound(ApiResponse.Fail($"Uçuş tipi bulunamadı: {id}"));

        return Ok(ApiResponse<FlightTypeDto>.Ok(flightType));
    }

    /// <summary>
    /// Koda göre uçuş tipi getir
    /// </summary>
    /// <param name="code">Uçuş tipi kodu (PAX, CGO, POS)</param>
    [HttpGet("code/{code}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<FlightTypeDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetByCode(string code)
    {
        var flightType = await _flightTypeService.GetByCodeAsync(code);
        if (flightType == null)
            return NotFound(ApiResponse.Fail($"Uçuş tipi bulunamadı: {code}"));

        return Ok(ApiResponse<FlightTypeDto>.Ok(flightType));
    }

    /// <summary>
    /// Cache'i yenile
    /// </summary>
    [HttpPost("refresh-cache")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public async Task<IActionResult> RefreshCache()
    {
        await _flightTypeService.RefreshCacheAsync();
        _logger.LogInformation("Uçuş tipi cache'i yenilendi");

        return Ok(ApiResponse.Ok("Uçuş tipi cache'i başarıyla yenilendi"));
    }
}
