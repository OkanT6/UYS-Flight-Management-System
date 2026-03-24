using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using IdentityService.API.Data.Context;
using IdentityService.API.Data.Models.Entities;
using IdentityService.API.Services.Interfaces;
using IdentityService.API.Helpers;
using UYS.Shared.DTOs.Auth; // OtpPurpose için

namespace IdentityService.API.Services.ServiceClasses;

public class OtpService : IOtpService
{
    private readonly IdentityDbContext _context;
    private readonly ISmsService _smsService;
    private readonly ILogger<OtpService> _logger;
    private readonly IConfiguration _configuration;

    private const int OTP_LENGTH = 6;
    private const int MAX_ATTEMPTS = 3;

    public OtpService(
        IdentityDbContext context,
        ISmsService smsService,
        ILogger<OtpService> logger,
        IConfiguration configuration)
    {
        _context = context;
        _smsService = smsService;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<string> GenerateAndSendOtpAsync(string phoneNumber, OtpPurpose purpose, Guid? userId = null)
    {
        // Önceki kullanılmamış OTP'leri iptal et
        await InvalidateOtpAsync(phoneNumber, purpose);

        // Yeni OTP oluştur
        var code = GenerateOtpCode();
        var expirationMinutes = Convert.ToInt32(
            _configuration["Otp:ExpirationMinutes"] ?? "5");

        var otp = new OtpCode
        {
            PhoneNumber = PhoneHelper.Normalize(phoneNumber),
            Code = code,
            Purpose = purpose,
            UserId = userId,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes)
        };

        _context.OtpCodes.Add(otp);
        await _context.SaveChangesAsync();

        // SMS gönder
        var smsResult = await _smsService.SendOtpAsync(phoneNumber, code);

        if (!smsResult.Success)
        {
            _logger.LogWarning("OTP SMS gönderilemedi: {Phone}, Hata: {Error}",
                phoneNumber, smsResult.ErrorMessage);
            throw new Exception($"SMS gönderilemedi: {smsResult.ErrorMessage}");
        }

        _logger.LogInformation("OTP gönderildi: {Phone}, Purpose: {Purpose}",
            phoneNumber, purpose);

        return code;
    }

    public async Task<OtpVerificationResult> VerifyOtpAsync(string phoneNumber, string code, OtpPurpose purpose)
    {
        var normalizedPhone = PhoneHelper.Normalize(phoneNumber);

        var otp = await _context.OtpCodes
            .Where(o => o.PhoneNumber == normalizedPhone
                     && o.Purpose == purpose
                     && !o.IsUsed)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

        if (otp == null)
        {
            return new OtpVerificationResult(false, "Doğrulama kodu bulunamadı. Lütfen yeni kod isteyin.", null);
        }

        // Süre kontrolü
        if (DateTime.UtcNow > otp.ExpiresAt)
        {
            return new OtpVerificationResult(false, "Doğrulama kodunun süresi dolmuş. Lütfen yeni kod isteyin.", null);
        }

        // Deneme sayısı kontrolü
        if (otp.AttemptCount >= MAX_ATTEMPTS)
        {
            otp.IsUsed = true;
            await _context.SaveChangesAsync();
            return new OtpVerificationResult(false, "Çok fazla hatalı deneme. Lütfen yeni kod isteyin.", null);
        }

        // Kod kontrolü
        if (otp.Code != code)
        {
            otp.AttemptCount++;
            await _context.SaveChangesAsync();

            var remainingAttempts = MAX_ATTEMPTS - otp.AttemptCount;
            return new OtpVerificationResult(false,
                $"Geçersiz doğrulama kodu. {remainingAttempts} deneme hakkınız kaldı.", null);
        }

        // Başarılı doğrulama
        otp.IsUsed = true;
        otp.UsedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("OTP doğrulandı: {Phone}, Purpose: {Purpose}",
            phoneNumber, purpose);

        return new OtpVerificationResult(true, null, otp.Id);
    }

    public async Task InvalidateOtpAsync(string phoneNumber, OtpPurpose purpose)
    {
        var normalizedPhone = PhoneHelper.Normalize(phoneNumber);

        var otps = await _context.OtpCodes
            .Where(o => o.PhoneNumber == normalizedPhone
                     && o.Purpose == purpose
                     && !o.IsUsed)
            .ToListAsync();

        foreach (var otp in otps)
        {
            otp.IsUsed = true;
        }

        await _context.SaveChangesAsync();
    }

    private static string GenerateOtpCode()
    {
        var bytes = new byte[4];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        var number = BitConverter.ToUInt32(bytes, 0) % 1000000;
        return number.ToString("D6");
    }
}