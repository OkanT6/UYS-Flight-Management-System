namespace ReferenceManager.Domain.Entities;

/// <summary>
/// Rota entity'si - İki istasyon arasındaki uçuş hattı
/// Örnek: IST-ESB, SAW-ADB
/// </summary>
public class Route : BaseEntity
{
    /// <summary>
    /// Kalkış istasyonu ID
    /// </summary>
    public Guid OriginStationId { get; set; }

    /// <summary>
    /// Varış istasyonu ID
    /// </summary>
    public Guid DestinationStationId { get; set; }

    /// <summary>
    /// Rota kodu - Otomatik oluşturulur
    /// Format: {OriginIATA}-{DestinationIATA}
    /// Örnek: IST-ESB, SAW-ADB
    /// </summary>
    public string RouteCode { get; set; } = string.Empty;

    /// <summary>
    /// Mesafe (km)
    /// Örnek: 450
    /// </summary>
    public int? Distance { get; set; }

    /// <summary>
    /// Tahmini uçuş süresi (dakika)
    /// Örnek: 55
    /// </summary>
    public int? FlightDuration { get; set; }

    // Navigation properties
    /// <summary>
    /// Kalkış istasyonu
    /// </summary>
    public virtual Station OriginStation { get; set; } = null!;

    /// <summary>
    /// Varış istasyonu
    /// </summary>
    public virtual Station DestinationStation { get; set; } = null!;
}
