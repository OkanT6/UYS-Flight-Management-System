namespace UYS.Shared.DTOs.Auth;

// OtpPurpose artık UYS.Shared içinde tanımlanacak
public record ResendOtpDto(
    string PhoneNumber,
    OtpPurpose Purpose,
    Guid? UserId = null
);

// OtpPurpose enum'ı UYS.Shared'a taşındı
public enum OtpPurpose
{
    Registration = 1,
    Login = 2,
    PasswordReset = 3,
    PhoneVerification = 4
}