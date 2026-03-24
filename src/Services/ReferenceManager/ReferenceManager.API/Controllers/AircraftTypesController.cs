using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReferenceManager.Application.DTOs.AircraftTypes;
using ReferenceManager.Application.DTOs.Common;
using ReferenceManager.Application.Interfaces.Services;

namespace ReferenceManager.API.Controllers;

/// <summary>
/// Uçak tipi yönetimi API endpoint'leri
/// </summary>
[ApiController]
[Route("api/aircraft-types")]
[Produces("application/json")]
public class AircraftTypesController : ControllerBase
{
    private readonly IAircraftTypeService _aircraftTypeService;
    private readonly ILogger<AircraftTypesController> _logger;

    public AircraftTypesController(IAircraftTypeService aircraftTypeService, ILogger<AircraftTypesController> logger)
    {
        _aircraftTypeService = aircraftTypeService;
        _logger = logger;
    }

    /// <summary>
    /// Tüm aktif uçak tiplerini listeler (cache destekli)
    /// </summary>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<AircraftTypeListDto>>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var aircraftTypes = await _aircraftTypeService.GetAllActiveAsync();
        return Ok(ApiResponse<IEnumerable<AircraftTypeListDto>>.Ok(aircraftTypes));
    }

    /// <summary>
    /// Sayfalı uçak tipi listesi
    /// </summary>
    [HttpGet("paged")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<AircraftTypeDto>>), 200)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var result = await _aircraftTypeService.GetPagedAsync(pageNumber, pageSize, search);
        return Ok(ApiResponse<PagedResultDto<AircraftTypeDto>>.Ok(result));
    }

    /// <summary>
    /// ID ile uçak tipi getir
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<AircraftTypeDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var aircraftType = await _aircraftTypeService.GetByIdAsync(id);
        if (aircraftType == null)
            return NotFound(ApiResponse.Fail($"Uçak tipi bulunamadı: {id}"));

        return Ok(ApiResponse<AircraftTypeDto>.Ok(aircraftType));
    }

    /// <summary>
    /// Tip koduna göre uçak tipi getir (cache destekli)
    /// </summary>
    /// <param name="code">Tip kodu (örn: A320, B738)</param>
    [HttpGet("code/{code}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<AircraftTypeDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetByTypeCode(string code)
    {
        var aircraftType = await _aircraftTypeService.GetByTypeCodeAsync(code);
        if (aircraftType == null)
            return NotFound(ApiResponse.Fail($"Uçak tipi bulunamadı: {code}"));

        return Ok(ApiResponse<AircraftTypeDto>.Ok(aircraftType));
    }

    /// <summary>
    /// Üreticiye göre uçak tiplerini getir
    /// </summary>
    /// <param name="manufacturer">Üretici (örn: Airbus, Boeing)</param>
    [HttpGet("manufacturer/{manufacturer}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<AircraftTypeListDto>>), 200)]
    public async Task<IActionResult> GetByManufacturer(string manufacturer)
    {
        var aircraftTypes = await _aircraftTypeService.GetByManufacturerAsync(manufacturer);
        return Ok(ApiResponse<IEnumerable<AircraftTypeListDto>>.Ok(aircraftTypes));
    }

    /// <summary>
    /// Uçak tipi ara
    /// </summary>
    [HttpGet("search")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<AircraftTypeListDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            return BadRequest(ApiResponse.Fail("Arama terimi en az 2 karakter olmalıdır"));

        var aircraftTypes = await _aircraftTypeService.SearchAsync(term);
        return Ok(ApiResponse<IEnumerable<AircraftTypeListDto>>.Ok(aircraftTypes));
    }

    /// <summary>
    /// Yeni uçak tipi oluştur
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<AircraftTypeDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Create([FromBody] CreateAircraftTypeDto dto)
    {
        var userId = GetCurrentUserId();
        var aircraftType = await _aircraftTypeService.CreateAsync(dto, userId);

        _logger.LogInformation("Uçak tipi oluşturuldu: {TypeCode} - {Model} by User: {UserId}",
            aircraftType.TypeCode, aircraftType.Model, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = aircraftType.Id },
            ApiResponse<AircraftTypeDto>.Ok(aircraftType, "Uçak tipi başarıyla oluşturuldu"));
    }

    /// <summary>
    /// Uçak tipi güncelle
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<AircraftTypeDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAircraftTypeDto dto)
    {
        var userId = GetCurrentUserId();
        var aircraftType = await _aircraftTypeService.UpdateAsync(id, dto, userId);

        _logger.LogInformation("Uçak tipi güncellendi: {TypeCode} by User: {UserId}",
            aircraftType.TypeCode, userId);

        return Ok(ApiResponse<AircraftTypeDto>.Ok(aircraftType, "Uçak tipi başarıyla güncellendi"));
    }

    /// <summary>
    /// Uçak tipi sil (soft delete)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        await _aircraftTypeService.DeleteAsync(id, userId);

        _logger.LogInformation("Uçak tipi silindi: {Id} by User: {UserId}", id, userId);

        return Ok(ApiResponse.Ok("Uçak tipi başarıyla silindi"));
    }

    /// <summary>
    /// Cache'i yenile
    /// </summary>
    [HttpPost("refresh-cache")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public async Task<IActionResult> RefreshCache()
    {
        await _aircraftTypeService.RefreshCacheAsync();
        _logger.LogInformation("Uçak tipi cache'i yenilendi");

        return Ok(ApiResponse.Ok("Uçak tipi cache'i başarıyla yenilendi"));
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.FindFirst("sub")?.Value;

        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
