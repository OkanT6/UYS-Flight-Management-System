using ReferenceManager.Domain.Entities;

namespace ReferenceManager.Domain.Interfaces;

/// <summary>
/// AircraftType repository interface - Uçak tipi özel operasyonları
/// </summary>
public interface IAircraftTypeRepository : IRepository<AircraftType>
{
    /// <summary>
    /// Tip koduna göre uçak tipi getir
    /// </summary>
    /// <param name="typeCode">Tip kodu (örn: A320)</param>
    Task<AircraftType?> GetByTypeCodeAsync(string typeCode);

    /// <summary>
    /// Tip kodu mevcut mu kontrol et
    /// </summary>
    /// <param name="typeCode">Tip kodu</param>
    /// <param name="excludeId">Hariç tutulacak ID (güncelleme için)</param>
    Task<bool> TypeCodeExistsAsync(string typeCode, Guid? excludeId = null);

    /// <summary>
    /// Üreticiye göre uçak tiplerini getir
    /// </summary>
    /// <param name="manufacturer">Üretici adı (örn: Airbus)</param>
    Task<IEnumerable<AircraftType>> GetByManufacturerAsync(string manufacturer);

    /// <summary>
    /// Modele göre uçak tipi ara
    /// </summary>
    /// <param name="searchTerm">Arama terimi</param>
    Task<IEnumerable<AircraftType>> SearchByModelAsync(string searchTerm);
}
