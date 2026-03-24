namespace UYS.Shared.DTOs.Auth;

public record RegisterSendOtpDto(
    string ApiKey,        // 🔐 Kayıt için API Key gerekli
    string PhoneNumber,   // Türkiye formatı: 5XX XXX XX XX
    string FullName
);