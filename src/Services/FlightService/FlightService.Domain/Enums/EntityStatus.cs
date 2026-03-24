namespace FlightService.Domain.Enums;

/// <summary>
/// Entity durumu - Soft delete için kullanılır
/// </summary>
public enum EntityStatus
{
    /// <summary>
    /// Pasif (silinmiş sayılır, ama veritabanında kalır)
    /// </summary>
    Passive = 0,

    /// <summary>
    /// Aktif (normal kullanımda)
    /// </summary>
    Active = 1
}
