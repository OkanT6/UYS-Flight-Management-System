using IdentityService.API.Controllers;
using IdentityService.API.Data.Context;
using IdentityService.API.Data.Models.Entities;
using IdentityService.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.API.Services.ServiceClasses;

/// <summary>
/// Kullanıcı yönetim servisi implementasyonu
/// </summary>
public class UserManagementService : IUserManagementService
{
    private readonly IdentityDbContext _context;
    private readonly ILogger<UserManagementService> _logger;

    public UserManagementService(IdentityDbContext context, ILogger<UserManagementService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<UserListDto>> GetAllUsersAsync()
    {
        var users = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();

        return users.Select(u => new UserListDto
        {
            Id = u.Id,
            PhoneNumber = u.PhoneNumber,
            FullName = u.FullName,
            IsActive = u.IsActive,
            IsPhoneVerified = u.IsPhoneVerified,
            Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList(),
            CreatedAt = u.CreatedAt,
            LastLoginAt = u.LastLoginAt
        }).ToList();
    }

    public async Task<UserDetailDto?> GetUserByIdAsync(Guid userId)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            return null;

        var allRoles = await GetAllRolesAsync();

        return new UserDetailDto
        {
            Id = user.Id,
            PhoneNumber = user.PhoneNumber,
            FullName = user.FullName,
            IsActive = user.IsActive,
            IsPhoneVerified = user.IsPhoneVerified,
            Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList(),
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt,
            FailedLoginAttempts = user.FailedLoginAttempts,
            LockoutEnd = user.LockoutEnd,
            AvailableRoles = allRoles
        };
    }

    public async Task<List<RoleDto>> GetAllRolesAsync()
    {
        var roles = await _context.Roles
            .OrderBy(r => r.Name)
            .ToListAsync();

        return roles.Select(r => new RoleDto
        {
            Id = r.Id,
            Name = r.Name,
            Description = r.Description
        }).ToList();
    }

    public async Task<bool> AssignRoleAsync(Guid userId, Guid roleId)
    {
        try
        {
            // Kullanıcı ve rol var mı kontrol et
            var userExists = await _context.Users.AnyAsync(u => u.Id == userId);
            var roleExists = await _context.Roles.AnyAsync(r => r.Id == roleId);

            if (!userExists || !roleExists)
                return false;

            // Zaten atanmış mı kontrol et
            var alreadyAssigned = await _context.UserRoles
                .AnyAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (alreadyAssigned)
                return true; // Zaten var, başarılı say

            var userRole = new UserRole
            {
                UserId = userId,
                RoleId = roleId,
                AssignedAt = DateTime.UtcNow
            };

            _context.UserRoles.Add(userRole);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Rol atandı: User={UserId}, Role={RoleId}", userId, roleId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rol atama hatası: User={UserId}, Role={RoleId}", userId, roleId);
            return false;
        }
    }

    public async Task<bool> RemoveRoleAsync(Guid userId, Guid roleId)
    {
        try
        {
            var userRole = await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);

            if (userRole == null)
                return false;

            _context.UserRoles.Remove(userRole);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Rol kaldırıldı: User={UserId}, Role={RoleId}", userId, roleId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rol kaldırma hatası: User={UserId}, Role={RoleId}", userId, roleId);
            return false;
        }
    }

    public async Task<bool> BanUserAsync(Guid userId, string? reason = null)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            user.IsActive = false;
            user.LockoutEnd = DateTime.MaxValue; // Süresiz ban

            await _context.SaveChangesAsync();

            _logger.LogWarning("Kullanıcı banlandı: User={UserId}, Reason={Reason}", userId, reason);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ban hatası: User={UserId}", userId);
            return false;
        }
    }

    public async Task<bool> UnbanUserAsync(Guid userId)
    {
        try
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            user.IsActive = true;
            user.LockoutEnd = null;
            user.FailedLoginAttempts = 0;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Kullanıcı banı kaldırıldı: User={UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ban kaldırma hatası: User={UserId}", userId);
            return false;
        }
    }

    public async Task<UserStatsDto> GetUserStatsAsync()
    {
        var users = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .ToListAsync();

        var roleStats = users
            .SelectMany(u => u.UserRoles)
            .GroupBy(ur => ur.Role.Name)
            .ToDictionary(g => g.Key, g => g.Count());

        return new UserStatsDto
        {
            TotalUsers = users.Count,
            ActiveUsers = users.Count(u => u.IsActive),
            BannedUsers = users.Count(u => !u.IsActive),
            VerifiedUsers = users.Count(u => u.IsPhoneVerified),
            UsersByRole = roleStats
        };
    }
}
