namespace FlightService.Application.DTOs.Common;

/// <summary>
/// Standart API yanıt wrapper'ı
/// Tüm API yanıtları bu formatta döner
/// </summary>
public class ApiResponse
{
    /// <summary>
    /// İşlem başarılı mı?
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Bilgi mesajı
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Hata mesajları listesi
    /// </summary>
    public List<string>? Errors { get; set; }

    /// <summary>
    /// Başarılı yanıt oluştur
    /// </summary>
    public static ApiResponse Ok(string? message = null) => new()
    {
        Success = true,
        Message = message
    };

    /// <summary>
    /// Hatalı yanıt oluştur (tekli hata)
    /// </summary>
    public static ApiResponse Fail(string error) => new()
    {
        Success = false,
        Errors = new List<string> { error }
    };

    /// <summary>
    /// Hatalı yanıt oluştur (çoklu hata)
    /// </summary>
    public static ApiResponse Fail(List<string> errors) => new()
    {
        Success = false,
        Errors = errors
    };
}

/// <summary>
/// Generic API yanıt wrapper'ı (data ile)
/// </summary>
/// <typeparam name="T">Dönen veri tipi</typeparam>
public class ApiResponse<T> : ApiResponse
{
    /// <summary>
    /// Yanıt verisi
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Başarılı yanıt oluştur (data ile)
    /// </summary>
    public static ApiResponse<T> Ok(T data, string? message = null) => new()
    {
        Success = true,
        Data = data,
        Message = message
    };

    /// <summary>
    /// Hatalı yanıt oluştur (tekli hata)
    /// </summary>
    public new static ApiResponse<T> Fail(string error) => new()
    {
        Success = false,
        Errors = new List<string> { error }
    };

    /// <summary>
    /// Hatalı yanıt oluştur (çoklu hata)
    /// </summary>
    public new static ApiResponse<T> Fail(List<string> errors) => new()
    {
        Success = false,
        Errors = errors
    };
}
