using ReferenceManager.Application.DTOs.Common;
using ReferenceManager.Application.DTOs.Stations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Interfaces.Services
{
    /// <summary>
    /// İstasyon service interface
    /// </summary>
    public interface IStationService
    {
        #region Query Operations

        /// <summary>
        /// ID ile istasyon getir
        /// </summary>
        Task<StationDto?> GetByIdAsync(Guid id);

        /// <summary>
        /// ICAO koduna göre istasyon getir (cache destekli)
        /// </summary>
        Task<StationDto?> GetByIcaoCodeAsync(string icaoCode);

        /// <summary>
        /// IATA koduna göre istasyon getir
        /// </summary>
        Task<StationDto?> GetByIataCodeAsync(string iataCode);

        /// <summary>
        /// Tüm aktif istasyonlar listesi (cache destekli)
        /// </summary>
        Task<IEnumerable<StationListDto>> GetAllActiveAsync();

        /// <summary>
        /// Ülkeye göre istasyonlar
        /// </summary>
        Task<IEnumerable<StationListDto>> GetByCountryAsync(string country);

        /// <summary>
        /// Sayfalı istasyon listesi
        /// </summary>
        Task<PagedResultDto<StationDto>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null, string? country = null);

        /// <summary>
        /// İsme göre istasyon ara
        /// </summary>
        Task<IEnumerable<StationListDto>> SearchAsync(string searchTerm);

        #endregion

        #region Command Operations

        /// <summary>
        /// Yeni istasyon oluştur
        /// </summary>
        Task<StationDto> CreateAsync(CreateStationDto dto, Guid? userId = null);

        /// <summary>
        /// İstasyon güncelle
        /// </summary>
        Task<StationDto> UpdateAsync(Guid id, UpdateStationDto dto, Guid? userId = null);

        /// <summary>
        /// İstasyon sil (soft delete)
        /// </summary>
        Task DeleteAsync(Guid id, Guid? userId = null);

        #endregion

        #region Cache Operations

        /// <summary>
        /// Cache'i yenile (tüm istasyonlar)
        /// </summary>
        Task RefreshCacheAsync();

        #endregion
    }
}
