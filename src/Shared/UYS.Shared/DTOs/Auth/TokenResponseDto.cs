namespace UYS.Shared.DTOs.Auth;

public record TokenResponseDto(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    string TokenType
);