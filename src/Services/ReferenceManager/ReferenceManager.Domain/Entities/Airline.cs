namespace ReferenceManager.Domain.Entities;

/// <summary>
/// Havayolu şirketi entity'si
/// Örnek: THY, Pegasus, SunExpress
/// </summary>
public class Airline : BaseEntity
{
    /// <summary>
    /// ICAO kodu - 3 harfli uluslararası kod
    /// Örnek: THY, PGT, SXS
    /// </summary>
    public string IcaoCode { get; set; } = string.Empty;

    /// <summary>
    /// IATA kodu - 2 harfli ticari kod
    /// Örnek: TK, PC, XQ
    /// </summary>
    public string IataCode { get; set; } = string.Empty;

    /// <summary>
    /// Havayolu adı
    /// Örnek: Türk Hava Yolları, Pegasus Airlines
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Ülke
    /// Örnek: Türkiye, Germany
    /// </summary>
    public string? Country { get; set; }

    /// <summary>
    /// Logo URL'i
    /// Örnek: /images/airlines/tk.png
    /// </summary>
    public string? LogoUrl { get; set; }
}
