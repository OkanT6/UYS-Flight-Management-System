using FlightService.Domain.Enums;

namespace FlightService.Domain.Entities;

/// <summary>
/// Tüm entity'lerin türediği base class
/// Ortak alanları içerir: Id, Status, CreatedAt, UpdatedAt, CreatedBy, UpdatedBy
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Benzersiz tanımlayıcı (Primary Key)
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Durum: Active/Passive (Soft delete için)
    /// Passive yapılan kayıtlar silinmiş sayılır ama DB'de kalır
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
    /// Oluşturan kullanıcı ID (IdentityService'ten)
    /// </summary>
    public Guid? CreatedBy { get; set; }

    /// <summary>
    /// Güncelleyen kullanıcı ID
    /// </summary>
    public Guid? UpdatedBy { get; set; }
}
