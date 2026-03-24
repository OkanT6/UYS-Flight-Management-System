using ReferenceManager.Application.DTOs.AircraftTypes;
using ReferenceManager.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Interfaces.Services
{
    /// <summary>
    /// Uçak tipi service interface
    /// </summary>
    public interface IAircraftTypeService
    {
        #region Query Operations

        /// <summary>
        /// ID ile uçak tipi getir
        /// </summary>
        Task<AircraftTypeDto?> GetByIdAsync(Guid id);

        /// <summary>
        /// Tip koduna göre uçak tipi getir (cache destekli)
        /// </summary>
        Task<AircraftTypeDto?> GetByTypeCodeAsync(string typeCode);

        /// <summary>
        /// Tüm aktif uçak tipleri listesi (cache destekli)
        /// </summary>
        Task<IEnumerable<AircraftTypeListDto>> GetAllActiveAsync();

        /// <summary>
        /// Üreticiye göre uçak tipleri
        /// </summary>
        Task<IEnumerable<AircraftTypeListDto>> GetByManufacturerAsync(string manufacturer);

        /// <summary>
        /// Sayfalı uçak tipi listesi
        /// </summary>
        Task<PagedResultDto<AircraftTypeDto>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm = null);

        /// <summary>
        /// Model veya tip koduna göre ara
        /// </summary>
        Task<IEnumerable<AircraftTypeListDto>> SearchAsync(string searchTerm);

        #endregion

        #region Command Operations

        /// <summary>
        /// Yeni uçak tipi oluştur
        /// </summary>
        Task<AircraftTypeDto> CreateAsync(CreateAircraftTypeDto dto, Guid? userId = null);

        /// <summary>
        /// Uçak tipi güncelle
        /// </summary>
        Task<AircraftTypeDto> UpdateAsync(Guid id, UpdateAircraftTypeDto dto, Guid? userId = null);

        /// <summary>
        /// Uçak tipi sil (soft delete)
        /// </summary>
        Task DeleteAsync(Guid id, Guid? userId = null);

        #endregion

        #region Cache Operations

        /// <summary>
        /// Cache'i yenile (tüm uçak tipleri)
        /// </summary>
        Task RefreshCacheAsync();

        #endregion
    }
}
