namespace IdentityService.API.Services.Interfaces
{
    public interface ISmsService
    {
        Task<SmsResult> SendOtpAsync(string phoneNumber, string otpCode);
    }

    public record SmsResult(bool Success, string? MessageId, string? ErrorMessage);
}
