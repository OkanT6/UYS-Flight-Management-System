namespace UYS.Shared.DTOs.Auth;

public record UserInfoDto(
    Guid Id,
    string PhoneNumber,  // Email yerine PhoneNumber
    string FullName,
    List<string> Roles,
    DateTime CreatedAt,
    DateTime? LastLoginAt
);