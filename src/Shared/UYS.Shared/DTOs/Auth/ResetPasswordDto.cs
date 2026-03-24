namespace UYS.Shared.DTOs.Auth;

public record ResetPasswordDto(
    Guid UserId,
    string OtpCode,
    string NewPassword,
    string ConfirmPassword
);