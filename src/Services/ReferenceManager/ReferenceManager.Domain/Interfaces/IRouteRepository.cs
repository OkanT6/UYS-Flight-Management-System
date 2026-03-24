using ReferenceManager.Domain.Entities;

namespace ReferenceManager.Domain.Interfaces;

/// <summary>
/// Route repository interface - Rota özel operasyonları
/// </summary>
public interface IRouteRepository : IRepository<Route>
{
    /// <summary>
    /// Kalkış ve varış istasyonlarına göre rota getir
    /// </summary>
    /// <param name="originId">Kalkış istasyonu ID</param>
    /// <param name="destinationId">Varış istasyonu ID</param>
    Task<Route?> GetByStationsAsync(Guid originId, Guid destinationId);

    /// <summary>
    /// Rota koduna göre rota getir
    /// </summary>
    /// <param name="routeCode">Rota kodu (örn: IST-ESB)</param>
    Task<Route?> GetByRouteCodeAsync(string routeCode);

    /// <summary>
    /// Rota mevcut mu kontrol et
    /// </summary>
    /// <param name="originId">Kalkış istasyonu ID</param>
    /// <param name="destinationId">Varış istasyonu ID</param>
    /// <param name="excludeId">Hariç tutulacak ID (güncelleme için)</param>
    Task<bool> RouteExistsAsync(Guid originId, Guid destinationId, Guid? excludeId = null);

    /// <summary>
    /// Kalkış istasyonuna göre rotaları getir
    /// </summary>
    /// <param name="originStationId">Kalkış istasyonu ID</param>
    Task<IEnumerable<Route>> GetByOriginAsync(Guid originStationId);

    /// <summary>
    /// Varış istasyonuna göre rotaları getir
    /// </summary>
    /// <param name="destinationStationId">Varış istasyonu ID</param>
    Task<IEnumerable<Route>> GetByDestinationAsync(Guid destinationStationId);

    /// <summary>
    /// İstasyon bilgileriyle birlikte rota getir (Include)
    /// </summary>
    /// <param name="id">Rota ID</param>
    Task<Route?> GetWithStationsAsync(Guid id);

    /// <summary>
    /// Tüm rotaları istasyon bilgileriyle birlikte getir
    /// </summary>
    Task<IEnumerable<Route>> GetAllWithStationsAsync();
}
