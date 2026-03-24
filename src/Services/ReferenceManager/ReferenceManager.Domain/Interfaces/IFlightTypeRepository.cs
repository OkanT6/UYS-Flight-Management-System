using ReferenceManager.Domain.Entities;

namespace ReferenceManager.Domain.Interfaces;

/// <summary>
/// FlightType repository interface - Uçuş tipi özel operasyonları
/// </summary>
public interface IFlightTypeRepository : IRepository<FlightType>
{
    /// <summary>
    /// Koda göre uçuş tipi getir
    /// </summary>
    /// <param name="code">Tip kodu (örn: PAX)</param>
    Task<FlightType?> GetByCodeAsync(string code);

    /// <summary>
    /// Kod mevcut mu kontrol et
    /// </summary>
    /// <param name="code">Tip kodu</param>
    /// <param name="excludeId">Hariç tutulacak ID (güncelleme için)</param>
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);

    /// <summary>
    /// Sıralı liste getir (SortOrder'a göre)
    /// </summary>
    Task<IEnumerable<FlightType>> GetAllOrderedAsync();
}
