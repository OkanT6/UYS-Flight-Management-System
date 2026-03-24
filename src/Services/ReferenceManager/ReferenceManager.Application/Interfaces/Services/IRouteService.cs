using ReferenceManager.Application.DTOs.Common;
using ReferenceManager.Application.DTOs.Routes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Interfaces.Services
{
    /// <summary>
    /// Rota service interface
    /// </summary>
    public interface IRouteService
    {
        #region Query Operations

        /// <summary>
        /// ID ile rota getir
        /// </summary>
        Task<RouteDto?> GetByIdAsync(Guid id);

        /// <summary>
        /// Rota koduna göre rota getir (cache destekli)
        /// </summary>
        Task<RouteDto?> GetByRouteCodeAsync(string routeCode);

        /// <summary>
        /// Kalkış ve varış istasyonlarına göre rota getir
        /// </summary>
        Task<RouteDto?> GetByStationsAsync(Guid originId, Guid destinationId);

        /// <summary>
        /// Tüm aktif rotalar listesi (cache destekli)
        /// </summary>
        Task<IEnumerable<RouteListDto>> GetAllActiveAsync();

        /// <summary>
        /// Kalkış istasyonuna göre rotalar
        /// </summary>
        Task<IEnumerable<RouteListDto>> GetByOriginAsync(Guid originStationId);

        /// <summary>
        /// Varış istasyonuna göre rotalar
        /// </summary>
        Task<IEnumerable<RouteListDto>> GetByDestinationAsync(Guid destinationStationId);

        /// <summary>
        /// Sayfalı rota listesi
        /// </summary>
        Task<PagedResultDto<RouteDto>> GetPagedAsync(int pageNumber, int pageSize);

        #endregion

        #region Command Operations

        /// <summary>
        /// Yeni rota oluştur
        /// </summary>
        Task<RouteDto> CreateAsync(CreateRouteDto dto, Guid? userId = null);

        /// <summary>
        /// Rota güncelle
        /// </summary>
        Task<RouteDto> UpdateAsync(Guid id, UpdateRouteDto dto, Guid? userId = null);

        /// <summary>
        /// Rota sil (soft delete)
        /// </summary>
        Task DeleteAsync(Guid id, Guid? userId = null);

        #endregion

        #region Cache Operations

        /// <summary>
        /// Cache'i yenile (tüm rotalar)
        /// </summary>
        Task RefreshCacheAsync();

        #endregion
    }
}
