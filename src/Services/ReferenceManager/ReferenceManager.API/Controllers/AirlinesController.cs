using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReferenceManager.Application.DTOs.Airlines;
using ReferenceManager.Application.DTOs.Common;
using ReferenceManager.Application.Interfaces.Services;

namespace ReferenceManager.API.Controllers;

/// <summary>
/// Havayolu yönetimi API endpoint'leri
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AirlinesController : ControllerBase
{
    private readonly IAirlineService _airlineService;
    private readonly ILogger<AirlinesController> _logger;

    public AirlinesController(IAirlineService airlineService, ILogger<AirlinesController> logger)
    {
        _airlineService = airlineService;
        _logger = logger;
    }

    /// <summary>
    /// Tüm aktif havayollarını listeler (cache destekli)
    /// </summary>
    /// <returns>Havayolu listesi</returns>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<AirlineListDto>>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var airlines = await _airlineService.GetAllActiveAsync();
        return Ok(ApiResponse<IEnumerable<AirlineListDto>>.Ok(airlines));
    }

    /// <summary>
    /// Sayfalı havayolu listesi
    /// </summary>
    /// <param name="pageNumber">Sayfa numarası (varsayılan: 1)</param>
    /// <param name="pageSize">Sayfa boyutu (varsayılan: 10)</param>
    /// <param name="search">Arama terimi (opsiyonel)</param>
    /// <returns>Sayfalı havayolu listesi</returns>
    [HttpGet("paged")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<AirlineDto>>), 200)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null)
    {
        var result = await _airlineService.GetPagedAsync(pageNumber, pageSize, search);
        return Ok(ApiResponse<PagedResultDto<AirlineDto>>.Ok(result));
    }

    /// <summary>
    /// ID ile havayolu getir
    /// </summary>
    /// <param name="id">Havayolu ID</param>
    /// <returns>Havayolu detayı</returns>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<AirlineDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var airline = await _airlineService.GetByIdAsync(id);
        if (airline == null)
            return NotFound(ApiResponse.Fail($"Havayolu bulunamadı: {id}"));

        return Ok(ApiResponse<AirlineDto>.Ok(airline));
    }

    /// <summary>
    /// IATA koduna göre havayolu getir (cache destekli)
    /// </summary>
    /// <param name="code">IATA kodu (örn: TK)</param>
    /// <returns>Havayolu detayı</returns>
    [HttpGet("iata/{code}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<AirlineDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetByIataCode(string code)
    {
        var airline = await _airlineService.GetByIataCodeAsync(code);
        if (airline == null)
            return NotFound(ApiResponse.Fail($"Havayolu bulunamadı: {code}"));

        return Ok(ApiResponse<AirlineDto>.Ok(airline));
    }

    /// <summary>
    /// ICAO koduna göre havayolu getir
    /// </summary>
    /// <param name="code">ICAO kodu (örn: THY)</param>
    /// <returns>Havayolu detayı</returns>
    [HttpGet("icao/{code}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<AirlineDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetByIcaoCode(string code)
    {
        var airline = await _airlineService.GetByIcaoCodeAsync(code);
        if (airline == null)
            return NotFound(ApiResponse.Fail($"Havayolu bulunamadı: {code}"));

        return Ok(ApiResponse<AirlineDto>.Ok(airline));
    }

    /// <summary>
    /// Havayolu ara
    /// </summary>
    /// <param name="term">Arama terimi (en az 2 karakter)</param>
    /// <returns>Eşleşen havayolları</returns>
    [HttpGet("search")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<AirlineListDto>>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    public async Task<IActionResult> Search([FromQuery] string term)
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            return BadRequest(ApiResponse.Fail("Arama terimi en az 2 karakter olmalıdır"));

        var airlines = await _airlineService.SearchAsync(term);
        return Ok(ApiResponse<IEnumerable<AirlineListDto>>.Ok(airlines));
    }

    /// <summary>
    /// Yeni havayolu oluştur
    /// </summary>
    /// <param name="dto">Havayolu bilgileri</param>
    /// <returns>Oluşturulan havayolu</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<AirlineDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Create([FromBody] CreateAirlineDto dto)
    {
        var userId = GetCurrentUserId();
        var airline = await _airlineService.CreateAsync(dto, userId);

        _logger.LogInformation("Havayolu oluşturuldu: {IataCode} - {Name} by User: {UserId}",
            airline.IataCode, airline.Name, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = airline.Id },
            ApiResponse<AirlineDto>.Ok(airline, "Havayolu başarıyla oluşturuldu"));
    }

    /// <summary>
    /// Havayolu güncelle
    /// </summary>
    /// <param name="id">Havayolu ID</param>
    /// <param name="dto">Güncellenecek bilgiler</param>
    /// <returns>Güncellenmiş havayolu</returns>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<AirlineDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateAirlineDto dto)
    {
        var userId = GetCurrentUserId();
        var airline = await _airlineService.UpdateAsync(id, dto, userId);

        _logger.LogInformation("Havayolu güncellendi: {IataCode} by User: {UserId}",
            airline.IataCode, userId);

        return Ok(ApiResponse<AirlineDto>.Ok(airline, "Havayolu başarıyla güncellendi"));
    }

    /// <summary>
    /// Havayolu sil (soft delete)
    /// </summary>
    /// <param name="id">Havayolu ID</param>
    /// <returns>Başarı durumu</returns>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        await _airlineService.DeleteAsync(id, userId);

        _logger.LogInformation("Havayolu silindi: {Id} by User: {UserId}", id, userId);

        return Ok(ApiResponse.Ok("Havayolu başarıyla silindi"));
    }

    /// <summary>
    /// Cache'i yenile
    /// </summary>
    /// <returns>Başarı durumu</returns>
    [HttpPost("refresh-cache")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public async Task<IActionResult> RefreshCache()
    {
        await _airlineService.RefreshCacheAsync();
        _logger.LogInformation("Havayolu cache'i yenilendi");

        return Ok(ApiResponse.Ok("Havayolu cache'i başarıyla yenilendi"));
    }

    /// <summary>
    /// JWT'den kullanıcı ID'sini al
    /// </summary>
    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.FindFirst("sub")?.Value;

        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
