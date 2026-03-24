namespace UYS.Shared.DTOs.Auth;

public record ForgotPasswordResponseDto(
    Guid UserId,
    string PhoneNumberMasked,
    string Message
);