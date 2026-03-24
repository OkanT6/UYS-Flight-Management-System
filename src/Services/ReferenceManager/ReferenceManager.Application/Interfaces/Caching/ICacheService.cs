using ReferenceManager.Application.DTOs.AircraftTypes;
using ReferenceManager.Application.DTOs.Airlines;
using ReferenceManager.Application.DTOs.FlightTypes;
using ReferenceManager.Application.DTOs.Routes;
using ReferenceManager.Application.DTOs.Stations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Interfaces.Caching
{
    /// <summary>
    /// Redis cache service interface
    /// </summary>
    public interface ICacheService
    {
        #region Generic Operations

        /// <summary>
        /// Cache'den değer al
        /// </summary>
        Task<T?> GetAsync<T>(string key) where T : class;

        /// <summary>
        /// Cache'e değer yaz
        /// </summary>
        Task SetAsync<T>(string key, T value, TimeSpan? expiry = null) where T : class;

        /// <summary>
        /// Cache'den değer sil
        /// </summary>
        Task RemoveAsync(string key);

        /// <summary>
        /// Pattern'e göre cache'den sil (örn: ref:airline:*)
        /// </summary>
        Task RemoveByPatternAsync(string pattern);

        /// <summary>
        /// Key mevcut mu kontrol et
        /// </summary>
        Task<bool> ExistsAsync(string key);

        #endregion

        #region Airline Cache Operations

        /// <summary>
        /// IATA koduna göre havayolu getir
        /// </summary>
        Task<AirlineDto?> GetAirlineAsync(string iataCode);

        /// <summary>
        /// Havayolunu cache'e yaz
        /// </summary>
        Task SetAirlineAsync(AirlineDto airline);

        /// <summary>
        /// Tüm aktif havayolları listesi getir
        /// </summary>
        Task<IEnumerable<AirlineListDto>?> GetAirlineListAsync();

        /// <summary>
        /// Havayolu listesini cache'e yaz
        /// </summary>
        Task SetAirlineListAsync(IEnumerable<AirlineListDto> airlines);

        /// <summary>
        /// Belirli havayolunu cache'den sil
        /// </summary>
        Task InvalidateAirlineAsync(string iataCode);

        /// <summary>
        /// Tüm havayolu cache'lerini sil
        /// </summary>
        Task InvalidateAllAirlinesAsync();

        #endregion

        #region Station Cache Operations

        /// <summary>
        /// ICAO koduna göre istasyon getir
        /// </summary>
        Task<StationDto?> GetStationAsync(string icaoCode);

        /// <summary>
        /// İstasyonu cache'e yaz
        /// </summary>
        Task SetStationAsync(StationDto station);

        /// <summary>
        /// Tüm aktif istasyonlar listesi getir
        /// </summary>
        Task<IEnumerable<StationListDto>?> GetStationListAsync();

        /// <summary>
        /// İstasyon listesini cache'e yaz
        /// </summary>
        Task SetStationListAsync(IEnumerable<StationListDto> stations);

        /// <summary>
        /// Belirli istasyonu cache'den sil
        /// </summary>
        Task InvalidateStationAsync(string icaoCode);

        /// <summary>
        /// Tüm istasyon cache'lerini sil
        /// </summary>
        Task InvalidateAllStationsAsync();

        #endregion

        #region AircraftType Cache Operations

        /// <summary>
        /// Tip koduna göre uçak tipi getir
        /// </summary>
        Task<AircraftTypeDto?> GetAircraftTypeAsync(string typeCode);

        /// <summary>
        /// Uçak tipini cache'e yaz
        /// </summary>
        Task SetAircraftTypeAsync(AircraftTypeDto aircraftType);

        /// <summary>
        /// Tüm aktif uçak tipleri listesi getir
        /// </summary>
        Task<IEnumerable<AircraftTypeListDto>?> GetAircraftTypeListAsync();

        /// <summary>
        /// Uçak tipi listesini cache'e yaz
        /// </summary>
        Task SetAircraftTypeListAsync(IEnumerable<AircraftTypeListDto> aircraftTypes);

        /// <summary>
        /// Belirli uçak tipini cache'den sil
        /// </summary>
        Task InvalidateAircraftTypeAsync(string typeCode);

        /// <summary>
        /// Tüm uçak tipi cache'lerini sil
        /// </summary>
        Task InvalidateAllAircraftTypesAsync();

        #endregion

        #region Route Cache Operations

        /// <summary>
        /// Rota koduna göre rota getir
        /// </summary>
        Task<RouteDto?> GetRouteAsync(string routeCode);

        /// <summary>
        /// Rotayı cache'e yaz
        /// </summary>
        Task SetRouteAsync(RouteDto route);

        /// <summary>
        /// Tüm aktif rotalar listesi getir
        /// </summary>
        Task<IEnumerable<RouteListDto>?> GetRouteListAsync();

        /// <summary>
        /// Rota listesini cache'e yaz
        /// </summary>
        Task SetRouteListAsync(IEnumerable<RouteListDto> routes);

        /// <summary>
        /// Belirli rotayı cache'den sil
        /// </summary>
        Task InvalidateRouteAsync(string routeCode);

        /// <summary>
        /// Tüm rota cache'lerini sil
        /// </summary>
        Task InvalidateAllRoutesAsync();

        #endregion

        #region FlightType Cache Operations

        /// <summary>
        /// Tüm aktif uçuş tipleri listesi getir
        /// </summary>
        Task<IEnumerable<FlightTypeListDto>?> GetFlightTypeListAsync();

        /// <summary>
        /// Uçuş tipi listesini cache'e yaz
        /// </summary>
        Task SetFlightTypeListAsync(IEnumerable<FlightTypeListDto> flightTypes);

        /// <summary>
        /// Tüm uçuş tipi cache'lerini sil
        /// </summary>
        Task InvalidateAllFlightTypesAsync();

        #endregion
    }
}
