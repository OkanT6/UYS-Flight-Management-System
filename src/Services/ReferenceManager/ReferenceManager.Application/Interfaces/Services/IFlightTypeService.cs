using ReferenceManager.Application.DTOs.FlightTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Interfaces.Services
{
    /// <summary>
    /// Uçuş tipi service interface
    /// FlightType genelde seed data olarak gelir, CRUD işlemleri sınırlıdır
    /// </summary>
    public interface IFlightTypeService
    {
        #region Query Operations

        /// <summary>
        /// ID ile uçuş tipi getir
        /// </summary>
        Task<FlightTypeDto?> GetByIdAsync(Guid id);

        /// <summary>
        /// Koda göre uçuş tipi getir
        /// </summary>
        Task<FlightTypeDto?> GetByCodeAsync(string code);

        /// <summary>
        /// Tüm aktif uçuş tipleri listesi (cache destekli)
        /// </summary>
        Task<IEnumerable<FlightTypeListDto>> GetAllActiveAsync();

        #endregion

        #region Cache Operations

        /// <summary>
        /// Cache'i yenile (tüm uçuş tipleri)
        /// </summary>
        Task RefreshCacheAsync();

        #endregion
    }
}
