using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReferenceManager.Application.DTOs.Common;
using ReferenceManager.Application.DTOs.Routes;
using ReferenceManager.Application.Interfaces.Services;

namespace ReferenceManager.API.Controllers;

/// <summary>
/// Rota yönetimi API endpoint'leri
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RoutesController : ControllerBase
{
    private readonly IRouteService _routeService;
    private readonly ILogger<RoutesController> _logger;

    public RoutesController(IRouteService routeService, ILogger<RoutesController> logger)
    {
        _routeService = routeService;
        _logger = logger;
    }

    /// <summary>
    /// Tüm aktif rotaları listeler (cache destekli)
    /// </summary>
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<RouteListDto>>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var routes = await _routeService.GetAllActiveAsync();
        return Ok(ApiResponse<IEnumerable<RouteListDto>>.Ok(routes));
    }

    /// <summary>
    /// Sayfalı rota listesi
    /// </summary>
    [HttpGet("paged")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<RouteDto>>), 200)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _routeService.GetPagedAsync(pageNumber, pageSize);
        return Ok(ApiResponse<PagedResultDto<RouteDto>>.Ok(result));
    }

    /// <summary>
    /// ID ile rota getir
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<RouteDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var route = await _routeService.GetByIdAsync(id);
        if (route == null)
            return NotFound(ApiResponse.Fail($"Rota bulunamadı: {id}"));

        return Ok(ApiResponse<RouteDto>.Ok(route));
    }

    /// <summary>
    /// Rota koduna göre rota getir (cache destekli)
    /// </summary>
    /// <param name="code">Rota kodu (örn: IST-ESB)</param>
    [HttpGet("code/{code}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<RouteDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> GetByRouteCode(string code)
    {
        var route = await _routeService.GetByRouteCodeAsync(code);
        if (route == null)
            return NotFound(ApiResponse.Fail($"Rota bulunamadı: {code}"));

        return Ok(ApiResponse<RouteDto>.Ok(route));
    }

    /// <summary>
    /// Kalkış istasyonuna göre rotaları getir
    /// </summary>
    /// <param name="stationId">Kalkış istasyonu ID</param>
    [HttpGet("origin/{stationId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<RouteListDto>>), 200)]
    public async Task<IActionResult> GetByOrigin(Guid stationId)
    {
        var routes = await _routeService.GetByOriginAsync(stationId);
        return Ok(ApiResponse<IEnumerable<RouteListDto>>.Ok(routes));
    }

    /// <summary>
    /// Varış istasyonuna göre rotaları getir
    /// </summary>
    /// <param name="stationId">Varış istasyonu ID</param>
    [HttpGet("destination/{stationId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<RouteListDto>>), 200)]
    public async Task<IActionResult> GetByDestination(Guid stationId)
    {
        var routes = await _routeService.GetByDestinationAsync(stationId);
        return Ok(ApiResponse<IEnumerable<RouteListDto>>.Ok(routes));
    }

    /// <summary>
    /// Yeni rota oluştur
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<RouteDto>), 201)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 409)]
    public async Task<IActionResult> Create([FromBody] CreateRouteDto dto)
    {
        var userId = GetCurrentUserId();
        var route = await _routeService.CreateAsync(dto, userId);

        _logger.LogInformation("Rota oluşturuldu: {RouteCode} by User: {UserId}",
            route.RouteCode, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = route.Id },
            ApiResponse<RouteDto>.Ok(route, "Rota başarıyla oluşturuldu"));
    }

    /// <summary>
    /// Rota güncelle
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<RouteDto>), 200)]
    [ProducesResponseType(typeof(ApiResponse), 400)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRouteDto dto)
    {
        var userId = GetCurrentUserId();
        var route = await _routeService.UpdateAsync(id, dto, userId);

        _logger.LogInformation("Rota güncellendi: {RouteCode} by User: {UserId}",
            route.RouteCode, userId);

        return Ok(ApiResponse<RouteDto>.Ok(route, "Rota başarıyla güncellendi"));
    }

    /// <summary>
    /// Rota sil (soft delete)
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(typeof(ApiResponse), 404)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        await _routeService.DeleteAsync(id, userId);

        _logger.LogInformation("Rota silindi: {Id} by User: {UserId}", id, userId);

        return Ok(ApiResponse.Ok("Rota başarıyla silindi"));
    }

    /// <summary>
    /// Cache'i yenile
    /// </summary>
    [HttpPost("refresh-cache")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    public async Task<IActionResult> RefreshCache()
    {
        await _routeService.RefreshCacheAsync();
        _logger.LogInformation("Rota cache'i yenilendi");

        return Ok(ApiResponse.Ok("Rota cache'i başarıyla yenilendi"));
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                       ?? User.FindFirst("sub")?.Value;

        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
