using IdentityService.API.Data.Models.Entities;

namespace IdentityService.API.Services.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(AppUser user, IEnumerable<string> roles);
    string GenerateRefreshToken();
    Task<bool> ValidateRefreshToken(Guid userId, string refreshToken);
    Task SaveRefreshToken(Guid userId, string refreshToken);
    Task RevokeRefreshToken(Guid userId);
}