using ReferenceManager.Application.DTOs.Airlines;
using ReferenceManager.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Interfaces.Services
{
    /// <summary>
    /// Havayolu service interface
    /// </summary>
    public interface IAirlineService
    {
        #region Query Operations

        /// <summary>
        /// ID ile havayolu getir
        /// </summary>
        Task<AirlineDto?> GetByIdAsync(Guid id);

        /// <summary>
        /// IATA koduna göre havayolu getir (cache destekli)
        /// </summary>
        Task<AirlineDto?> GetByIataCodeAsync(string iataCode);

        /// <summary>
        /// ICAO koduna göre havayolu getir
        /// </summary>
        Task<AirlineDto?> GetByIcaoCodeAsync(string icaoCode);

        /// <summary>
        /// Tüm aktif havayolları listesi (cache destekli)
        /// </summary>
        Task<IEnumerable<AirlineListDto>> GetAllActiveAsync();

        /// <summary>
        /// Sayfalı havayolu listesi
        /// </summary>
        Task<PagedResultDto<AirlineDto>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null);

        /// <summary>
        /// İsme göre havayolu ara
        /// </summary>
        Task<IEnumerable<AirlineListDto>> SearchAsync(string searchTerm);

        #endregion

        #region Command Operations

        /// <summary>
        /// Yeni havayolu oluştur
        /// </summary>
        Task<AirlineDto> CreateAsync(CreateAirlineDto dto, Guid? userId = null);

        /// <summary>
        /// Havayolu güncelle
        /// </summary>
        Task<AirlineDto> UpdateAsync(Guid id, UpdateAirlineDto dto, Guid? userId = null);

        /// <summary>
        /// Havayolu sil (soft delete)
        /// </summary>
        Task DeleteAsync(Guid id, Guid? userId = null);

        #endregion

        #region Cache Operations

        /// <summary>
        /// Cache'i yenile (tüm havayolları)
        /// </summary>
        Task RefreshCacheAsync();

        #endregion
    }
}
