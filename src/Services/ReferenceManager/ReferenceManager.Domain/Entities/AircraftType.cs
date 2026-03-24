namespace ReferenceManager.Domain.Entities;

/// <summary>
/// Uçak tipi entity'si
/// Örnek: A320, B738, A321neo
/// </summary>
public class AircraftType : BaseEntity
{
    /// <summary>
    /// Tip kodu - Yaygın kullanılan kısa kod
    /// Örnek: A320, B738, A21N
    /// </summary>
    public string TypeCode { get; set; } = string.Empty;

    /// <summary>
    /// ICAO tip kodu
    /// Örnek: A320, B738
    /// </summary>
    public string? IcaoCode { get; set; }

    /// <summary>
    /// Üretici firma
    /// Örnek: Airbus, Boeing, Embraer
    /// </summary>
    public string Manufacturer { get; set; } = string.Empty;

    /// <summary>
    /// Model adı
    /// Örnek: A320-200, 737-800, A321neo
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// Koltuk kapasitesi (yolcu)
    /// Örnek: 180, 189, 220
    /// </summary>
    public int? SeatCapacity { get; set; }

    /// <summary>
    /// Maksimum menzil (km)
    /// Örnek: 6100, 5765
    /// </summary>
    public int? MaxRange { get; set; }

    /// <summary>
    /// Cruise hızı (km/h)
    /// Örnek: 840, 850
    /// </summary>
    public int? CruiseSpeed { get; set; }

    /// <summary>
    /// Kategori
    /// Örnek: Narrow-body, Wide-body, Regional
    /// </summary>
    public string? Category { get; set; }
}
