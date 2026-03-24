using ReferenceManager.Domain.Enums;

namespace ReferenceManager.Domain.Entities;

/// <summary>
/// Tüm entity'lerin türediği base class
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Benzersiz tanımlayıcı
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Durum: Active/Passive (Soft delete için)
    /// </summary>
    public EntityStatus Status { get; set; } = EntityStatus.Active;

    /// <summary>
    /// Oluşturulma tarihi (UTC)
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Güncellenme tarihi (UTC)
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Oluşturan kullanıcı ID
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// Güncelleyen kullanıcı ID
    /// </summary>
    public Guid? UpdatedBy { get; set; }
}
