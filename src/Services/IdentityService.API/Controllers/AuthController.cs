using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IdentityService.API.Services.Interfaces;
using UYS.Shared.DTOs.Auth;
using System.Security.Claims;

namespace IdentityService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // ═══════════════════════════════════════════════════════════════════════
    // KAYIT
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Kayıt - Adım 1: OTP gönder (API Key gerekli)
    /// </summary>
    [HttpPost("register/send-otp")]
    public async Task<IActionResult> RegisterSendOtp([FromBody] RegisterSendOtpDto dto)
    {
        var result = await _authService.RegisterSendOtpAsync(dto);
        return ToActionResult(result);
    }

    /// <summary>
    /// Kayıt - Adım 2: OTP doğrula ve kullanıcı oluştur
    /// </summary>
    [HttpPost("register/verify")]
    public async Task<IActionResult> RegisterVerify([FromBody] RegisterVerifyDto dto)
    {
        var result = await _authService.RegisterVerifyAsync(dto);
        return ToActionResult(result);
    }

    // ═══════════════════════════════════════════════════════════════════════
    // GİRİŞ
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Giriş - Adım 1: Email/şifre doğrula ve OTP gönder
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        return ToActionResult(result);
    }

    ///// <summary>
    ///// Giriş - Adım 2: OTP doğrula ve token al
    ///// </summary>
    //[HttpPost("login/verify")]
    //public async Task<IActionResult> LoginVerify([FromBody] LoginVerifyDto dto)
    //{
    //    var result = await _authService.LoginVerifyAsync(dto);
    //    return ToActionResult(result);
    //}

    // ═══════════════════════════════════════════════════════════════════════
    // ŞİFRE
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Şifremi Unuttum - OTP gönder
    /// </summary>
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        var result = await _authService.ForgotPasswordAsync(dto);
        return ToActionResult(result);
    }

    /// <summary>
    /// Şifre Sıfırla
    /// </summary>
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        var result = await _authService.ResetPasswordAsync(dto);
        return ToActionResult(result);
    }

    // ═══════════════════════════════════════════════════════════════════════
    // TOKEN
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Token yenileme
    /// </summary>
    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto dto)
    {
        var result = await _authService.RefreshTokenAsync(dto);
        return ToActionResult(result);
    }

    /// <summary>
    /// Çıkış
    /// </summary>
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized();

        var result = await _authService.LogoutAsync(userId.Value);
        return ToActionResult(result);
    }

    // ═══════════════════════════════════════════════════════════════════════
    // KULLANICI
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Mevcut kullanıcı bilgisi
    /// </summary>
    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return Unauthorized();

        var result = await _authService.GetCurrentUserAsync(userId.Value);
        return ToActionResult(result);
    }

    // ═══════════════════════════════════════════════════════════════════════
    // OTP
    // ═══════════════════════════════════════════════════════════════════════

    /// <summary>
    /// OTP yeniden gönder
    /// </summary>
    [HttpPost("resend-otp")]
    public async Task<IActionResult> ResendOtp([FromBody] ResendOtpDto dto)
    {
        var result = await _authService.ResendOtpAsync(dto);
        return ToActionResult(result);
    }

    // ═══════════════════════════════════════════════════════════════════════
    // PRIVATE HELPERS
    // ═══════════════════════════════════════════════════════════════════════

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }

    private IActionResult ToActionResult(AuthResult result)
    {
        if (result.Success)
            return Ok(new { result.Message });

        return result.ErrorType switch
        {
            AuthErrorType.Unauthorized => Unauthorized(new { result.Message }),
            AuthErrorType.NotFound => NotFound(new { result.Message }),
            AuthErrorType.TooManyRequests => StatusCode(429, new { result.Message }),
            _ => BadRequest(new { result.Message })
        };
    }

    private IActionResult ToActionResult<T>(AuthResult<T> result)
    {
        if (result.Success)
            return Ok(result.Data);

        return result.ErrorType switch
        {
            AuthErrorType.Unauthorized => Unauthorized(new { result.Message }),
            AuthErrorType.NotFound => NotFound(new { result.Message }),
            AuthErrorType.TooManyRequests => StatusCode(429, new { result.Message }),
            _ => BadRequest(new { result.Message })
        };
    }
}