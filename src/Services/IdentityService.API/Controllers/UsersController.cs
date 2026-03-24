using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IdentityService.API.Services.Interfaces;
using IdentityService.API.Data;

namespace IdentityService.API.Controllers;

/// <summary>
/// Kullanıcı yönetim controller'ı
/// SuperAdmin yetkisi gerektirir
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public class UsersController : ControllerBase
{
    private readonly IUserManagementService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserManagementService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Tüm kullanıcıları listele
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<UserListDto>>), 200)]
    public async Task<IActionResult> GetAllUsers()
    {
        var result = await _userService.GetAllUsersAsync();
        return Ok(ApiResponse<List<UserListDto>>.Ok(result, "Kullanıcılar listelendi"));
    }

    /// <summary>
    /// Kullanıcı detayı getir
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<UserDetailDto>), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var result = await _userService.GetUserByIdAsync(id);
        if (result == null)
            return NotFound(ApiResponse.Fail("Kullanıcı bulunamadı"));

        return Ok(ApiResponse<UserDetailDto>.Ok(result));
    }

    /// <summary>
    /// Tüm rolleri listele
    /// </summary>
    [HttpGet("roles")]
    [ProducesResponseType(typeof(ApiResponse<List<RoleDto>>), 200)]
    public async Task<IActionResult> GetAllRoles()
    {
        var result = await _userService.GetAllRolesAsync();
        return Ok(ApiResponse<List<RoleDto>>.Ok(result));
    }

    /// <summary>
    /// Kullanıcıya rol ata
    /// </summary>
    [HttpPost("{userId:guid}/roles/{roleId:guid}")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> AssignRole(Guid userId, Guid roleId)
    {
        var success = await _userService.AssignRoleAsync(userId, roleId);
        if (!success)
            return BadRequest(ApiResponse.Fail("Rol atanamadı. Kullanıcı veya rol bulunamadı."));

        _logger.LogInformation("Rol atandı: User={UserId}, Role={RoleId}", userId, roleId);
        return Ok(ApiResponse.Ok("Rol başarıyla atandı"));
    }

    /// <summary>
    /// Kullanıcıdan rol kaldır
    /// </summary>
    [HttpDelete("{userId:guid}/roles/{roleId:guid}")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> RemoveRole(Guid userId, Guid roleId)
    {
        var success = await _userService.RemoveRoleAsync(userId, roleId);
        if (!success)
            return BadRequest(ApiResponse.Fail("Rol kaldırılamadı."));

        _logger.LogInformation("Rol kaldırıldı: User={UserId}, Role={RoleId}", userId, roleId);
        return Ok(ApiResponse.Ok("Rol başarıyla kaldırıldı"));
    }

    /// <summary>
    /// Kullanıcıyı banla (deaktive et)
    /// </summary>
    [HttpPost("{userId:guid}/ban")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> BanUser(Guid userId, [FromBody] BanUserDto? dto = null)
    {
        var success = await _userService.BanUserAsync(userId, dto?.Reason);
        if (!success)
            return BadRequest(ApiResponse.Fail("Kullanıcı banlanamadı."));

        _logger.LogWarning("Kullanıcı banlandı: User={UserId}, Reason={Reason}", userId, dto?.Reason);
        return Ok(ApiResponse.Ok("Kullanıcı başarıyla banlandı"));
    }

    /// <summary>
    /// Kullanıcının banını kaldır (aktive et)
    /// </summary>
    [HttpPost("{userId:guid}/unban")]
    [ProducesResponseType(typeof(ApiResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<IActionResult> UnbanUser(Guid userId)
    {
        var success = await _userService.UnbanUserAsync(userId);
        if (!success)
            return BadRequest(ApiResponse.Fail("Ban kaldırılamadı."));

        _logger.LogInformation("Kullanıcı banı kaldırıldı: User={UserId}", userId);
        return Ok(ApiResponse.Ok("Kullanıcı banı başarıyla kaldırıldı"));
    }

    /// <summary>
    /// Kullanıcı istatistikleri
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(ApiResponse<UserStatsDto>), 200)]
    public async Task<IActionResult> GetUserStats()
    {
        var result = await _userService.GetUserStatsAsync();
        return Ok(ApiResponse<UserStatsDto>.Ok(result));
    }
}

#region DTOs

public class UserListDto
{
    public Guid Id { get; set; }
    public string PhoneNumber { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public bool IsActive { get; set; }
    public bool IsPhoneVerified { get; set; }
    public List<string> Roles { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

public class UserDetailDto : UserListDto
{
    public int FailedLoginAttempts { get; set; }
    public DateTime? LockoutEnd { get; set; }
    public List<RoleDto> AvailableRoles { get; set; } = new();
}

public class RoleDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}

public class BanUserDto
{
    public string? Reason { get; set; }
}

public class UserStatsDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int BannedUsers { get; set; }
    public int VerifiedUsers { get; set; }
    public Dictionary<string, int> UsersByRole { get; set; } = new();
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }

    public static ApiResponse<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Data = data,
        Message = message
    };

    public static ApiResponse<T> Fail(string message) => new()
    {
        Success = false,
        Message = message
    };
}

public class ApiResponse
{
    public bool Success { get; set; }
    public string? Message { get; set; }

    public static ApiResponse Ok(string? message = null) => new() { Success = true, Message = message };
    public static ApiResponse Fail(string message) => new() { Success = false, Message = message };
}

#endregion
