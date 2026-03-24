namespace ReferenceManager.Domain.Entities;

/// <summary>
/// Havalimanı/İstasyon entity'si
/// Örnek: İstanbul Havalimanı, Sabiha Gökçen
/// </summary>
public class Station : BaseEntity
{
    /// <summary>
    /// ICAO kodu - 4 harfli uluslararası kod
    /// Örnek: LTFM, LTBA, LTFJ
    /// </summary>
    public string IcaoCode { get; set; } = string.Empty;

    /// <summary>
    /// IATA kodu - 3 harfli ticari kod
    /// Örnek: IST, ISL, SAW
    /// </summary>
    public string IataCode { get; set; } = string.Empty;

    /// <summary>
    /// Havalimanı adı
    /// Örnek: İstanbul Havalimanı
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Şehir
    /// Örnek: İstanbul, Ankara
    /// </summary>
    public string? City { get; set; }

    /// <summary>
    /// Ülke
    /// Örnek: Türkiye, Germany
    /// </summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>
    /// Ülke kodu (ISO 3166-1 alpha-2)
    /// Örnek: TR, DE, US
    /// </summary>
    public string? CountryCode { get; set; }

    /// <summary>
    /// Zaman dilimi (IANA)
    /// Örnek: Europe/Istanbul, Europe/Berlin
    /// </summary>
    public string? Timezone { get; set; }

    /// <summary>
    /// Enlem (Latitude)
    /// Örnek: 41.2753
    /// </summary>
    public decimal? Latitude { get; set; }

    /// <summary>
    /// Boylam (Longitude)
    /// Örnek: 28.7519
    /// </summary>
    public decimal? Longitude { get; set; }

    // Navigation properties
    /// <summary>
    /// Bu istasyondan kalkan rotalar
    /// </summary>
    public virtual ICollection<Route> OriginRoutes { get; set; } = new List<Route>();

    /// <summary>
    /// Bu istasyona inen rotalar
    /// </summary>
    public virtual ICollection<Route> DestinationRoutes { get; set; } = new List<Route>();
}
