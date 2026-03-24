using UYS.Shared.DTOs.Auth; // OtpPurpose için

namespace IdentityService.API.Services.Interfaces;

public interface IOtpService
{
    Task<string> GenerateAndSendOtpAsync(string phoneNumber, OtpPurpose purpose, Guid? userId = null);
    Task<OtpVerificationResult> VerifyOtpAsync(string phoneNumber, string code, OtpPurpose purpose);
    Task InvalidateOtpAsync(string phoneNumber, OtpPurpose purpose);
}

public record OtpVerificationResult(bool Success, string? ErrorMessage, Guid? OtpId);