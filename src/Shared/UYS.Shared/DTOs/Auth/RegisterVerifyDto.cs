namespace UYS.Shared.DTOs.Auth;

public record RegisterVerifyDto(
    string ApiKey,
    string PhoneNumber,
    string FullName,
    string Password,
    string ConfirmPassword,
    string OtpCode
);