namespace ReferenceManager.Domain.Enums;

/// <summary>
/// Tüm entity'ler için durum enum'u
/// </summary>
public enum EntityStatus
{
    /// <summary>
    /// Pasif - Soft delete veya devre dışı
    /// </summary>
    Passive = 0,

    /// <summary>
    /// Aktif - Kullanımda
    /// </summary>
    Active = 1
}
