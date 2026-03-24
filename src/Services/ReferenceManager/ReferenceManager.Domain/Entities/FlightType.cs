namespace ReferenceManager.Domain.Entities;

/// <summary>
/// Uçuş tipi entity'si
/// Örnek: Passenger, Cargo, Positioning
/// </summary>
public class FlightType : BaseEntity
{
    /// <summary>
    /// Tip kodu
    /// Örnek: PAX, CGO, POS
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Tip adı
    /// Örnek: Passenger, Cargo, Positioning
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Açıklama
    /// Örnek: Yolcu taşıma uçuşu
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Sıralama (UI'da gösterim için)
    /// </summary>
    public int SortOrder { get; set; } = 0;
}
