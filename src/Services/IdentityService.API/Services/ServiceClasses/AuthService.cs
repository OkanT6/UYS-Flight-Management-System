using Microsoft.EntityFrameworkCore;
using IdentityService.API.Data.Context;
using IdentityService.API.Data.Models.Entities;
using IdentityService.API.Data.Seeds;
using IdentityService.API.Services.Interfaces;
using UYS.Shared.DTOs.Auth;
using IdentityService.API.Helpers;

namespace IdentityService.API.Services.ServiceClasses;

public class AuthService : IAuthService
{
    private readonly IdentityDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IPasswordService _passwordService;
    private readonly IOtpService _otpService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;
    private readonly IWebHostEnvironment _environment;

    public AuthService(
        IdentityDbContext context,
        ITokenService tokenService,
        IPasswordService passwordService,
        IOtpService otpService,
        IConfiguration configuration,
        ILogger<AuthService> logger,
        IWebHostEnvironment environment)
    {
        _context = context;
        _tokenService = tokenService;
        _passwordService = passwordService;
        _otpService = otpService;
        _configuration = configuration;
        _logger = logger;
        _environment = environment;
    }

    // ═══════════════════════════════════════════════════════════════════════
    // KAYIT İŞLEMLERİ (OTP ZORUNLU)
    // ═══════════════════════════════════════════════════════════════════════

    public async Task<AuthResult> RegisterSendOtpAsync(RegisterSendOtpDto dto)
    {
        // API Key kontrolü
        if (!ValidateApiKey(dto.ApiKey))
        {
            return AuthResult.Fail("Geçersiz API Key. Kayıt için yetkiniz yok.", AuthErrorType.Unauthorized);
        }

        // Telefon formatı kontrolü
        if (!PhoneHelper.IsValidTurkishPhone(dto.PhoneNumber))
        {
            return AuthResult.Fail("Geçersiz telefon numarası. Türkiye formatında olmalı (5XX XXX XX XX).");
        }

        // Telefon kontrolü - zaten kayıtlı mı?
        var normalizedPhone = PhoneHelper.Normalize(dto.PhoneNumber);
        if (await _context.Users.AnyAsync(u => u.PhoneNumber == normalizedPhone))
        {
            return AuthResult.Fail("Bu telefon numarası zaten kayıtlı.");
        }

        // Rate limiting: Son 1 dakika içinde OTP gönderilmiş mi?
        var cooldownSeconds = _configuration.GetValue("Otp:ResendCooldownSeconds", 60);
        var recentOtp = await _context.OtpCodes
            .AnyAsync(o => o.PhoneNumber == normalizedPhone
                       && o.Purpose == OtpPurpose.Registration
                       && o.CreatedAt > DateTime.UtcNow.AddSeconds(-cooldownSeconds));

        if (recentOtp)
        {
            return AuthResult.Fail($"Lütfen yeni kod istemek için {cooldownSeconds} saniye bekleyin.", AuthErrorType.TooManyRequests);
        }

        // OTP gönder
        try
        {
            await _otpService.GenerateAndSendOtpAsync(dto.PhoneNumber, OtpPurpose.Registration);
            return AuthResult.Ok("Doğrulama kodu telefonunuza gönderildi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kayıt OTP gönderme hatası: {Phone}", dto.PhoneNumber);
            return AuthResult.Fail("SMS gönderilemedi. Lütfen daha sonra tekrar deneyin.");
        }
    }

    public async Task<AuthResult> RegisterVerifyAsync(RegisterVerifyDto dto)
    {
        // API Key kontrolü
        if (!ValidateApiKey(dto.ApiKey))
        {
            return AuthResult.Fail("Geçersiz API Key.", AuthErrorType.Unauthorized);
        }

        // OTP doğrula
        var otpResult = await _otpService.VerifyOtpAsync(dto.PhoneNumber, dto.OtpCode, OtpPurpose.Registration);
        if (!otpResult.Success)
        {
            return AuthResult.Fail(otpResult.ErrorMessage!);
        }

        // Şifre eşleşme kontrolü
        if (dto.Password != dto.ConfirmPassword)
        {
            return AuthResult.Fail("Şifreler eşleşmiyor.");
        }

        // Kullanıcı oluştur (Email yok!)
        var user = new AppUser
        {
            PhoneNumber = PhoneHelper.Normalize(dto.PhoneNumber),
            PasswordHash = _passwordService.HashPassword(dto.Password),
            FullName = dto.FullName,
            IsPhoneVerified = true,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.Users.Add(user);

        // Varsayılan rol: Viewer
        _context.UserRoles.Add(new UserRole
        {
            UserId = user.Id,
            RoleId = RoleSeed.ViewerRoleId,
            AssignedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        _logger.LogInformation("Yeni kullanıcı kaydı: {Phone}, {FullName}", dto.PhoneNumber, dto.FullName);

        return AuthResult.Ok("Kayıt başarılı. Giriş yapabilirsiniz.");
    }

    // ═══════════════════════════════════════════════════════════════════════
    // GİRİŞ İŞLEMLERİ (Development'ta OTP yok!)
    // ═══════════════════════════════════════════════════════════════════════

    public async Task<AuthResult<TokenResponseDto>> LoginAsync(LoginDto dto)
    {
        // Telefon ile kullanıcı bul
        var normalizedPhone = PhoneHelper.Normalize(dto.PhoneNumber);
        var user = await GetUserByPhoneWithRolesAsync(normalizedPhone);

        if (user == null || !user.IsActive)
        {
            return AuthResult<TokenResponseDto>.Fail("Geçersiz telefon numarası veya şifre.", AuthErrorType.Unauthorized);
        }

        // Hesap kilitli mi?
        if (IsUserLockedOut(user, out var lockoutMessage))
        {
            return AuthResult<TokenResponseDto>.Fail(lockoutMessage, AuthErrorType.Unauthorized);
        }

        // Şifre kontrolü
        if (!_passwordService.VerifyPassword(dto.Password, user.PasswordHash))
        {
            await HandleFailedLoginAttempt(user);
            return AuthResult<TokenResponseDto>.Fail("Geçersiz telefon numarası veya şifre.", AuthErrorType.Unauthorized);
        }

        // Development ortamında OTP istenmez!
        var requireOtpForLogin = _configuration.GetValue("Features:RequireOtpForLogin", false);

        if (!requireOtpForLogin)
        {
            // ✅ Direkt token döndür (Development)
            await ResetLoginAttempts(user);
            var tokenResponse = await GenerateTokenResponse(user);
            _logger.LogInformation("Kullanıcı girişi (OTP'siz): {Phone}", user.PhoneNumber);
            return AuthResult<TokenResponseDto>.Ok(tokenResponse);
        }

        // 🔒 Production: OTP gönder (bu özellik şimdilik kapalı)
        // İleride production'a geçildiğinde bu kısım aktif olacak
        // try
        // {
        //     await _otpService.GenerateAndSendOtpAsync(user.PhoneNumber, OtpPurpose.Login, user.Id);
        //     return AuthResult<TokenResponseDto>.Fail("OTP gönderildi, /login/verify endpoint'ini kullanın.");
        // }
        // catch (Exception ex)
        // {
        //     _logger.LogError(ex, "Login OTP gönderme hatası: {Phone}", dto.PhoneNumber);
        //     return AuthResult<TokenResponseDto>.Fail("SMS gönderilemedi. Lütfen daha sonra tekrar deneyin.");
        // }

        // Şimdilik her zaman direkt token döndür
        await ResetLoginAttempts(user);
        var token = await GenerateTokenResponse(user);
        _logger.LogInformation("Kullanıcı girişi: {Phone}", user.PhoneNumber);
        return AuthResult<TokenResponseDto>.Ok(token);
    }

    // ═══════════════════════════════════════════════════════════════════════
    // ŞİFRE İŞLEMLERİ (TELEFON İLE - OTP ZORUNLU)
    // ═══════════════════════════════════════════════════════════════════════

    public async Task<AuthResult<ForgotPasswordResponseDto>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        // Telefon formatı kontrolü
        if (!PhoneHelper.IsValidTurkishPhone(dto.PhoneNumber))
        {
            return AuthResult<ForgotPasswordResponseDto>.Fail("Geçersiz telefon numarası.");
        }

        var normalizedPhone = PhoneHelper.Normalize(dto.PhoneNumber);
        var user = await _context.Users.FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone);

        // Güvenlik: Kullanıcı bulunamasa bile başarılı görün (user enumeration koruması)
        if (user == null)
        {
            return AuthResult<ForgotPasswordResponseDto>.Ok(new ForgotPasswordResponseDto(
                UserId: Guid.Empty,
                PhoneNumberMasked: PhoneHelper.Mask(dto.PhoneNumber),
                Message: "Eğer bu telefon numarası kayıtlıysa, doğrulama kodu gönderildi."
            ));
        }

        if (!user.IsActive)
        {
            return AuthResult<ForgotPasswordResponseDto>.Fail("Hesabınız devre dışı.");
        }

        // Rate limiting
        var cooldownSeconds = _configuration.GetValue("Otp:ResendCooldownSeconds", 60);
        var recentOtp = await _context.OtpCodes
            .AnyAsync(o => o.PhoneNumber == normalizedPhone
                       && o.Purpose == OtpPurpose.PasswordReset
                       && o.CreatedAt > DateTime.UtcNow.AddSeconds(-cooldownSeconds));

        if (recentOtp)
        {
            return AuthResult<ForgotPasswordResponseDto>.Fail(
                $"Lütfen yeni kod istemek için {cooldownSeconds} saniye bekleyin.",
                AuthErrorType.TooManyRequests);
        }

        try
        {
            await _otpService.GenerateAndSendOtpAsync(user.PhoneNumber, OtpPurpose.PasswordReset, user.Id);

            return AuthResult<ForgotPasswordResponseDto>.Ok(new ForgotPasswordResponseDto(
                UserId: user.Id,
                PhoneNumberMasked: PhoneHelper.Mask(user.PhoneNumber),
                Message: "Doğrulama kodu telefonunuza gönderildi."
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Şifre sıfırlama OTP hatası: {Phone}", dto.PhoneNumber);
            return AuthResult<ForgotPasswordResponseDto>.Fail("SMS gönderilemedi. Lütfen daha sonra tekrar deneyin.");
        }
    }

    public async Task<AuthResult> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _context.Users.FindAsync(dto.UserId);

        if (user == null || !user.IsActive)
        {
            return AuthResult.Fail("Geçersiz işlem.");
        }

        // OTP doğrula
        var otpResult = await _otpService.VerifyOtpAsync(user.PhoneNumber, dto.OtpCode, OtpPurpose.PasswordReset);
        if (!otpResult.Success)
        {
            return AuthResult.Fail(otpResult.ErrorMessage!);
        }

        // Şifre eşleşme kontrolü
        if (dto.NewPassword != dto.ConfirmPassword)
        {
            return AuthResult.Fail("Şifreler eşleşmiyor.");
        }

        // Şifreyi güncelle
        user.PasswordHash = _passwordService.HashPassword(dto.NewPassword);
        user.FailedLoginAttempts = 0;
        user.LockoutEnd = null;
        await _context.SaveChangesAsync();

        // Tüm refresh token'ları iptal et
        await _tokenService.RevokeRefreshToken(user.Id);

        _logger.LogInformation("Şifre sıfırlandı: {Phone}", user.PhoneNumber);

        return AuthResult.Ok("Şifreniz başarıyla değiştirildi. Yeni şifrenizle giriş yapabilirsiniz.");
    }

    // ═══════════════════════════════════════════════════════════════════════
    // TOKEN İŞLEMLERİ
    // ═══════════════════════════════════════════════════════════════════════

    public async Task<AuthResult<TokenResponseDto>> RefreshTokenAsync(RefreshTokenDto dto)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == dto.UserId);

        if (user == null || !user.IsActive)
        {
            return AuthResult<TokenResponseDto>.Fail("Geçersiz kullanıcı.", AuthErrorType.Unauthorized);
        }

        var isValid = await _tokenService.ValidateRefreshToken(user.Id, dto.RefreshToken);
        if (!isValid)
        {
            return AuthResult<TokenResponseDto>.Fail("Geçersiz refresh token.", AuthErrorType.Unauthorized);
        }

        var tokenResponse = await GenerateTokenResponse(user);

        return AuthResult<TokenResponseDto>.Ok(tokenResponse);
    }

    public async Task<AuthResult> LogoutAsync(Guid userId)
    {
        await _tokenService.RevokeRefreshToken(userId);
        return AuthResult.Ok("Çıkış başarılı.");
    }

    // ═══════════════════════════════════════════════════════════════════════
    // KULLANICI BİLGİSİ (Email kaldırıldı!)
    // ═══════════════════════════════════════════════════════════════════════

    public async Task<AuthResult<UserInfoDto>> GetCurrentUserAsync(Guid userId)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            return AuthResult<UserInfoDto>.Fail("Kullanıcı bulunamadı.", AuthErrorType.NotFound);
        }

        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();

        return AuthResult<UserInfoDto>.Ok(new UserInfoDto(
            user.Id,
            user.PhoneNumber,  // Email yerine PhoneNumber
            user.FullName,
            roles,
            user.CreatedAt,
            user.LastLoginAt
        ));
    }

    // ═══════════════════════════════════════════════════════════════════════
    // OTP YENİDEN GÖNDER (1 DAKİKA BEKLEME)
    // ═══════════════════════════════════════════════════════════════════════

    public async Task<AuthResult> ResendOtpAsync(ResendOtpDto dto)
    {
        var normalizedPhone = PhoneHelper.Normalize(dto.PhoneNumber);

        // Rate limiting: Son 1 dakika içinde OTP gönderilmiş mi?
        var cooldownSeconds = _configuration.GetValue("Otp:ResendCooldownSeconds", 60);
        var recentOtp = await _context.OtpCodes
            .AnyAsync(o => o.PhoneNumber == normalizedPhone
                       && o.Purpose == dto.Purpose
                       && o.CreatedAt > DateTime.UtcNow.AddSeconds(-cooldownSeconds));

        if (recentOtp)
        {
            return AuthResult.Fail($"Lütfen yeni kod istemek için {cooldownSeconds} saniye bekleyin.", AuthErrorType.TooManyRequests);
        }

        try
        {
            await _otpService.GenerateAndSendOtpAsync(dto.PhoneNumber, dto.Purpose, dto.UserId);
            return AuthResult.Ok("Yeni doğrulama kodu gönderildi.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OTP yeniden gönderme hatası: {Phone}", dto.PhoneNumber);
            return AuthResult.Fail("SMS gönderilemedi. Lütfen daha sonra tekrar deneyin.");
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    // PRIVATE HELPER METODLAR
    // ═══════════════════════════════════════════════════════════════════════

    private bool ValidateApiKey(string apiKey)
    {
        var validApiKey = _configuration["Security:RegistrationApiKey"];
        return !string.IsNullOrEmpty(validApiKey) && apiKey == validApiKey;
    }

    private async Task<AppUser?> GetUserByPhoneWithRolesAsync(string normalizedPhone)
    {
        return await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.PhoneNumber == normalizedPhone);
    }

    private static bool IsUserLockedOut(AppUser user, out string message)
    {
        message = string.Empty;

        if (user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.UtcNow)
        {
            var remainingMinutes = (int)(user.LockoutEnd.Value - DateTime.UtcNow).TotalMinutes + 1;
            message = $"Hesabınız kilitli. {remainingMinutes} dakika sonra tekrar deneyin.";
            return true;
        }

        return false;
    }

    private async Task HandleFailedLoginAttempt(AppUser user)
    {
        user.FailedLoginAttempts++;

        if (user.FailedLoginAttempts >= 5)
        {
            user.LockoutEnd = DateTime.UtcNow.AddMinutes(5);
            user.FailedLoginAttempts = 0;
            _logger.LogWarning("Hesap kilitlendi: {Phone}", user.PhoneNumber);
        }

        await _context.SaveChangesAsync();
    }

    private async Task ResetLoginAttempts(AppUser user)
    {
        user.FailedLoginAttempts = 0;
        user.LockoutEnd = null;
        user.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    private async Task<TokenResponseDto> GenerateTokenResponse(AppUser user)
    {
        var roles = user.UserRoles.Select(ur => ur.Role.Name).ToList();
        var accessToken = _tokenService.GenerateAccessToken(user, roles);
        var refreshToken = _tokenService.GenerateRefreshToken();

        await _tokenService.SaveRefreshToken(user.Id, refreshToken);

        var expiresIn = Convert.ToInt32(_configuration["Jwt:AccessTokenExpirationMinutes"] ?? "60") * 60;

        return new TokenResponseDto(accessToken, refreshToken, expiresIn, "Bearer");
    }
}
