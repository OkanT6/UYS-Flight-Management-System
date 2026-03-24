using ReferenceManager.Domain.Entities;

namespace ReferenceManager.Domain.Interfaces;

/// <summary>
/// Station repository interface - İstasyon özel operasyonları
/// </summary>
public interface IStationRepository : IRepository<Station>
{
    /// <summary>
    /// IATA koduna göre istasyon getir
    /// </summary>
    /// <param name="iataCode">IATA kodu (örn: IST)</param>
    Task<Station?> GetByIataCodeAsync(string iataCode);

    /// <summary>
    /// ICAO koduna göre istasyon getir
    /// </summary>
    /// <param name="icaoCode">ICAO kodu (örn: LTFM)</param>
    Task<Station?> GetByIcaoCodeAsync(string icaoCode);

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
    /// Ülkeye göre istasyonları getir
    /// </summary>
    /// <param name="country">Ülke adı</param>
    Task<IEnumerable<Station>> GetByCountryAsync(string country);

    /// <summary>
    /// İsme göre istasyon ara
    /// </summary>
    /// <param name="searchTerm">Arama terimi</param>
    Task<IEnumerable<Station>> SearchByNameAsync(string searchTerm);
}
