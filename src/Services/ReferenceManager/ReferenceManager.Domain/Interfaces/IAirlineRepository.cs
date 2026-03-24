using ReferenceManager.Domain.Entities;

namespace ReferenceManager.Domain.Interfaces;

/// <summary>
/// Airline repository interface - Havayolu özel operasyonları
/// </summary>
public interface IAirlineRepository : IRepository<Airline>
{
    /// <summary>
    /// IATA koduna göre havayolu getir
    /// </summary>
    /// <param name="iataCode">IATA kodu (örn: TK)</param>
    Task<Airline?> GetByIataCodeAsync(string iataCode);

    /// <summary>
    /// ICAO koduna göre havayolu getir
    /// </summary>
    /// <param name="icaoCode">ICAO kodu (örn: THY)</param>
    Task<Airline?> GetByIcaoCodeAsync(string icaoCode);

    /// <summary>
    /// IATA kodu mevcut mu kontrol et
    /// </summary>
    /// <param name="iataCode">IATA kodu</param>
    /// <param name="excludeId">Hariç tutulacak ID (güncelleme için)</param>
    Task<bool> IataCodeExistsAsync(string iataCode, Guid? excludeId = null);

    /// <summary>
    /// ICAO kodu mevcut mu kontrol et
    /// </summary>
    /// <param name="icaoCode">ICAO kodu</param>
    /// <param name="excludeId">Hariç tutulacak ID (güncelleme için)</param>
    Task<bool> IcaoCodeExistsAsync(string icaoCode, Guid? excludeId = null);

    /// <summary>
    /// İsme göre havayolu ara
    /// </summary>
    /// <param name="searchTerm">Arama terimi</param>
    Task<IEnumerable<Airline>> SearchByNameAsync(string searchTerm);
}
