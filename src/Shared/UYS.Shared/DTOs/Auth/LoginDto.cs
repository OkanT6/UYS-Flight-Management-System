namespace UYS.Shared.DTOs.Auth;

public record LoginDto(
    string PhoneNumber,  // Email yerine PhoneNumber
    string Password
);