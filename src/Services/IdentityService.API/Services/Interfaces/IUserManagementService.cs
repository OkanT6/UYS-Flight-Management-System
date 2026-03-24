using IdentityService.API.Controllers;

namespace IdentityService.API.Services.Interfaces;

/// <summary>
/// Kullanıcı yönetim servisi interface
/// </summary>
public interface IUserManagementService
{
    /// <summary>
    /// Tüm kullanıcıları listele
    /// </summary>
    Task<List<UserListDto>> GetAllUsersAsync();

    /// <summary>
    /// Kullanıcı detayı getir
    /// </summary>
    Task<UserDetailDto?> GetUserByIdAsync(Guid userId);

    /// <summary>
    /// Tüm rolleri listele
    /// </summary>
    Task<List<RoleDto>> GetAllRolesAsync();

    /// <summary>
    /// Kullanıcıya rol ata
    /// </summary>
    Task<bool> AssignRoleAsync(Guid userId, Guid roleId);

    /// <summary>
    /// Kullanıcıdan rol kaldır
    /// </summary>
    Task<bool> RemoveRoleAsync(Guid userId, Guid roleId);

    /// <summary>
    /// Kullanıcıyı banla
    /// </summary>
    Task<bool> BanUserAsync(Guid userId, string? reason = null);

    /// <summary>
    /// Kullanıcının banını kaldır
    /// </summary>
    Task<bool> UnbanUserAsync(Guid userId);

    /// <summary>
    /// Kullanıcı istatistikleri
    /// </summary>
    Task<UserStatsDto> GetUserStatsAsync();
}
