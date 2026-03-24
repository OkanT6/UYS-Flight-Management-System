using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReferenceManager.Application.DTOs.Common;
using ReferenceManager.Application.DTOs.Stations;
using ReferenceManager.Application.Interfaces.Services;

namespace ReferenceManager.API.Controllers;

/// <summary>
/// İstasyon (Havalimanı) yönetimi API endpoint'leri
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class StationsController : ControllerBase
{
    private readonly IStationService _stationService;
    private readonly ILogger<StationsController> _logger;

    public StationsController(IStationService stationService, ILogger<StationsController> logger)
    {
        _stationService = stationService;
        _logger = logger;
    }

    /// <summary>
    /// Tüm aktif istasyonları listeler (cache destekli)
    /// </summary>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StationListDto>>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var stations = await _stationService.GetAllActiveAsync();
        return Ok(ApiResponse<IEnumerable<StationListDto>>.Ok(stations));
    }

    /// <summary>
    /// Sayfalı istasyon listesi
    /// </summary>
    [HttpGet("paged")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<StationDto>>), 200)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? country = null)
    {
        var result = await _stationService.GetPagedAsync(pageNumber, pageSize, search, country);
        return Ok(ApiResponse<PagedResultDto<StationDto>>.Ok(result));
    }

    /// <summary>
    /// ID ile istasyon getir
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<StationDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var station = await _stationService.GetByIdAsync(id);
        if (station == null)
            return NotFound(ApiResponse.Fail($"İstasyon bulunamadı: {id}"));

        return Ok(ApiResponse<StationDto>.Ok(station));
    }

    /// <summary>
    /// ICAO koduna göre istasyon getir (cache destekli)
    /// </summary>
    /// <param name="code">ICAO kodu (örn: LTFM)</param>
    [HttpGet("icao/{code}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<StationDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetByIcaoCode(string code)
    {
        var station = await _stationService.GetByIcaoCodeAsync(code);
        if (station == null)
            return NotFound(ApiResponse.Fail($"İstasyon bulunamadı: {code}"));

        return Ok(ApiResponse<StationDto>.Ok(station));
    }

    /// <summary>
    /// IATA koduna göre istasyon getir
    /// </summary>
    /// <param name="code">IATA kodu (örn: IST)</param>
    [HttpGet("iata/{code}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<StationDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetByIataCode(string code)
    {
        var station = await _stationService.GetByIataCodeAsync(code);
        if (station == null)
            return NotFound(ApiResponse.Fail($"İstasyon bulunamadı: {code}"));

        return Ok(ApiResponse<StationDto>.Ok(station));
    }

    /// <summary>
    /// Ülkeye göre istasyonları getir
    /// </summary>
    /// <param name="country">Ülke adı</param>
    [HttpGet("country/{country}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StationListDto>>), 200)]
    public async Task<IActionResult> GetByCountry(string country)
    {
        var stations = await _stationService.GetByCountryAsync(country);
        return Ok(ApiResponse<IEnumerable<StationListDto>>.Ok(stations));
    }

    /// <summary>
    /// İstasyon ara
    /// </summary>
    [HttpGet("search")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<StationListDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            return BadRequest(ApiResponse.Fail("Arama terimi en az 2 karakter olmalıdır"));

        var stations = await _stationService.SearchAsync(term);
        return Ok(ApiResponse<IEnumerable<StationListDto>>.Ok(stations));
    }

    /// <summary>
    /// Yeni istasyon oluştur
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<StationDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Create([FromBody] CreateStationDto dto)
    {
        var userId = GetCurrentUserId();
        var station = await _stationService.CreateAsync(dto, userId);

        _logger.LogInformation("İstasyon oluşturuldu: {IcaoCode} - {Name} by User: {UserId}",
            station.IcaoCode, station.Name, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = station.Id },
            ApiResponse<StationDto>.Ok(station, "İstasyon başarıyla oluşturuldu"));
    }

    /// <summary>
    /// İstasyon güncelle
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<StationDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStationDto dto)
    {
        var userId = GetCurrentUserId();
        var station = await _stationService.UpdateAsync(id, dto, userId);

        _logger.LogInformation("İstasyon güncellendi: {IcaoCode} by User: {UserId}",
            station.IcaoCode, userId);

        return Ok(ApiResponse<StationDto>.Ok(station, "İstasyon başarıyla güncellendi"));
    }

    /// <summary>
    /// İstasyon sil (soft delete)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        await _stationService.DeleteAsync(id, userId);

        _logger.LogInformation("İstasyon silindi: {Id} by User: {UserId}", id, userId);

        return Ok(ApiResponse.Ok("İstasyon başarıyla silindi"));
    }

    /// <summary>
    /// Cache'i yenile
    /// </summary>
    [HttpPost("refresh-cache")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public async Task<IActionResult> RefreshCache()
    {
        await _stationService.RefreshCacheAsync();
        _logger.LogInformation("İstasyon cache'i yenilendi");

        return Ok(ApiResponse.Ok("İstasyon cache'i başarıyla yenilendi"));
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.FindFirst("sub")?.Value;

        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
