using IdentityService.API.Data.Models.Entities;
using UYS.Shared.DTOs.Auth;

namespace IdentityService.API.Services.Interfaces;

public interface IAuthService
{
    // Kayıt işlemleri
    Task<AuthResult> RegisterSendOtpAsync(RegisterSendOtpDto dto);
    Task<AuthResult> RegisterVerifyAsync(RegisterVerifyDto dto);

    // Giriş işlemleri
    Task<AuthResult<TokenResponseDto>> LoginAsync(LoginDto dto);
    //Task<AuthResult<TokenResponseDto>> LoginVerifyAsync(LoginVerifyDto dto);

    // Şifre işlemleri
    Task<AuthResult<ForgotPasswordResponseDto>> ForgotPasswordAsync(ForgotPasswordDto dto);
    Task<AuthResult> ResetPasswordAsync(ResetPasswordDto dto);

    // Token işlemleri
    Task<AuthResult<TokenResponseDto>> RefreshTokenAsync(RefreshTokenDto dto);
    Task<AuthResult> LogoutAsync(Guid userId);

    // Kullanıcı bilgisi
    Task<AuthResult<UserInfoDto>> GetCurrentUserAsync(Guid userId);

    // OTP yeniden gönder
    Task<AuthResult> ResendOtpAsync(ResendOtpDto dto);
}


// Generic Result sınıfıTask<AuthResult<LoginInitResponseDto>> LoginAsync(LoginDto dto);

public class AuthResult
{
    public bool Success { get; set; }
    public string? Message { get; set; }
    public AuthErrorType? ErrorType { get; set; }

    public static AuthResult Ok(string? message = null)
        => new() { Success = true, Message = message };

    public static AuthResult Fail(string message, AuthErrorType errorType = AuthErrorType.BadRequest)
        => new() { Success = false, Message = message, ErrorType = errorType };
}

public class AuthResult<T> : AuthResult
{
    public T? Data { get; set; }

    public static AuthResult<T> Ok(T data, string? message = null)
        => new() { Success = true, Data = data, Message = message };

    public new static AuthResult<T> Fail(string message, AuthErrorType errorType = AuthErrorType.BadRequest)
        => new() { Success = false, Message = message, ErrorType = errorType };
}

public enum AuthErrorType
{
    BadRequest,      // 400
    Unauthorized,    // 401
    NotFound,        // 404
    TooManyRequests  // 429
}