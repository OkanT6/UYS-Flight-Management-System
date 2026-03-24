namespace FlightArchive.Domain.Enums;

/// <summary>
/// Uçuş event tipleri
/// </summary>
public enum FlightEventType
{
    /// <summary>
    /// Yeni uçuş oluşturuldu
    /// </summary>
    Created = 0,

    /// <summary>
    /// Uçuş güncellendi
    /// </summary>
    Updated = 1,

    /// <summary>
    /// Uçuş durumu değişti
    /// </summary>
    StatusChanged = 2,

    /// <summary>
    /// Uçuş iptal edildi
    /// </summary>
    Cancelled = 3,

    /// <summary>
    /// Uçuş silindi
    /// </summary>
    Deleted = 4
}
