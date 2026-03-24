namespace UYS.Shared.DTOs.Auth;

public record RefreshTokenDto(
    Guid UserId,
    string RefreshToken
);