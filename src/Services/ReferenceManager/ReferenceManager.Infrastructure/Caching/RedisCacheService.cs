using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ReferenceManager.Application.DTOs.Airlines;
using ReferenceManager.Application.DTOs.AircraftTypes;
using ReferenceManager.Application.DTOs.FlightTypes;
using ReferenceManager.Application.DTOs.Routes;
using ReferenceManager.Application.DTOs.Stations;
using ReferenceManager.Application.Interfaces.Caching;
using StackExchange.Redis;

namespace ReferenceManager.Infrastructure.Caching
{
    /// <summary>
    /// Redis cache service implementasyonu
    /// </summary>
    public class RedisCacheService : ICacheService
    {
        private readonly IConnectionMultiplexer _redis;
        private readonly IDatabase _db;
        private readonly CacheSettings _settings;
        private readonly ILogger<RedisCacheService> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public RedisCacheService(
            IConnectionMultiplexer redis,
            IOptions<CacheSettings> settings,
            ILogger<RedisCacheService> logger)
        {
            _redis = redis;
            _db = redis.GetDatabase();
            _settings = settings.Value;
            _logger = logger;
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            };
        }

        #region Generic Operations

        public async Task<T?> GetAsync<T>(string key) where T : class
        {
            try
            {
                var value = await _db.StringGetAsync(key);
                if (value.IsNullOrEmpty) return null;

                return JsonSerializer.Deserialize<T>(value!, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache GET hatası. Key: {Key}", key);
                return null;
            }
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiry = null) where T : class
        {
            try
            {
                var json = JsonSerializer.Serialize(value, _jsonOptions);
                var expiryTime = expiry ?? TimeSpan.FromHours(_settings.DefaultExpirationHours);
                await _db.StringSetAsync(key, json, expiryTime);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache SET hatası. Key: {Key}", key);
            }
        }

        public async Task RemoveAsync(string key)
        {
            try
            {
                await _db.KeyDeleteAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache DELETE hatası. Key: {Key}", key);
            }
        }

        public async Task RemoveByPatternAsync(string pattern)
        {
            try
            {
                var server = _redis.GetServer(_redis.GetEndPoints().First());
                var keys = server.Keys(pattern: pattern).ToArray();

                if (keys.Length > 0)
                {
                    await _db.KeyDeleteAsync(keys);
                    _logger.LogDebug("{Count} key silindi. Pattern: {Pattern}", keys.Length, pattern);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache pattern DELETE hatası. Pattern: {Pattern}", pattern);
            }
        }

        public async Task<bool> ExistsAsync(string key)
        {
            try
            {
                return await _db.KeyExistsAsync(key);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cache EXISTS hatası. Key: {Key}", key);
                return false;
            }
        }

        #endregion

        #region Airline Cache Operations

        public async Task<AirlineDto?> GetAirlineAsync(string iataCode)
        {
            return await GetAsync<AirlineDto>(CacheKeys.Airline(iataCode));
        }

        public async Task SetAirlineAsync(AirlineDto airline)
        {
            await SetAsync(CacheKeys.Airline(airline.IataCode), airline);
        }

        public async Task<IEnumerable<AirlineListDto>?> GetAirlineListAsync()
        {
            return await GetAsync<List<AirlineListDto>>(CacheKeys.AirlineList);
        }

        public async Task SetAirlineListAsync(IEnumerable<AirlineListDto> airlines)
        {
            await SetAsync(
                CacheKeys.AirlineList,
                airlines.ToList(),
                TimeSpan.FromHours(_settings.ListExpirationHours));
        }

        public async Task InvalidateAirlineAsync(string iataCode)
        {
            await RemoveAsync(CacheKeys.Airline(iataCode));
        }

        public async Task InvalidateAllAirlinesAsync()
        {
            await RemoveAsync(CacheKeys.AirlineList);
            await RemoveByPatternAsync(CacheKeys.AirlinePattern);
        }

        #endregion

        #region Station Cache Operations

        public async Task<StationDto?> GetStationAsync(string icaoCode)
        {
            return await GetAsync<StationDto>(CacheKeys.Station(icaoCode));
        }

        public async Task SetStationAsync(StationDto station)
        {
            await SetAsync(CacheKeys.Station(station.IcaoCode), station);
        }

        public async Task<IEnumerable<StationListDto>?> GetStationListAsync()
        {
            return await GetAsync<List<StationListDto>>(CacheKeys.StationList);
        }

        public async Task SetStationListAsync(IEnumerable<StationListDto> stations)
        {
            await SetAsync(
                CacheKeys.StationList,
                stations.ToList(),
                TimeSpan.FromHours(_settings.ListExpirationHours));
        }

        public async Task InvalidateStationAsync(string icaoCode)
        {
            await RemoveAsync(CacheKeys.Station(icaoCode));
        }

        public async Task InvalidateAllStationsAsync()
        {
            await RemoveAsync(CacheKeys.StationList);
            await RemoveByPatternAsync(CacheKeys.StationPattern);
        }

        #endregion

        #region AircraftType Cache Operations

        public async Task<AircraftTypeDto?> GetAircraftTypeAsync(string typeCode)
        {
            return await GetAsync<AircraftTypeDto>(CacheKeys.AircraftType(typeCode));
        }

        public async Task SetAircraftTypeAsync(AircraftTypeDto aircraftType)
        {
            await SetAsync(CacheKeys.AircraftType(aircraftType.TypeCode), aircraftType);
        }

        public async Task<IEnumerable<AircraftTypeListDto>?> GetAircraftTypeListAsync()
        {
            return await GetAsync<List<AircraftTypeListDto>>(CacheKeys.AircraftTypeList);
        }

        public async Task SetAircraftTypeListAsync(IEnumerable<AircraftTypeListDto> aircraftTypes)
        {
            await SetAsync(
                CacheKeys.AircraftTypeList,
                aircraftTypes.ToList(),
                TimeSpan.FromHours(_settings.ListExpirationHours));
        }

        public async Task InvalidateAircraftTypeAsync(string typeCode)
        {
            await RemoveAsync(CacheKeys.AircraftType(typeCode));
        }

        public async Task InvalidateAllAircraftTypesAsync()
        {
            await RemoveAsync(CacheKeys.AircraftTypeList);
            await RemoveByPatternAsync(CacheKeys.AircraftTypePattern);
        }

        #endregion

        #region Route Cache Operations

        public async Task<RouteDto?> GetRouteAsync(string routeCode)
        {
            return await GetAsync<RouteDto>(CacheKeys.Route(routeCode));
        }

        public async Task SetRouteAsync(RouteDto route)
        {
            await SetAsync(CacheKeys.Route(route.RouteCode), route);
        }

        public async Task<IEnumerable<RouteListDto>?> GetRouteListAsync()
        {
            return await GetAsync<List<RouteListDto>>(CacheKeys.RouteList);
        }

        public async Task SetRouteListAsync(IEnumerable<RouteListDto> routes)
        {
            await SetAsync(
                CacheKeys.RouteList,
                routes.ToList(),
                TimeSpan.FromHours(_settings.ListExpirationHours));
        }

        public async Task InvalidateRouteAsync(string routeCode)
        {
            await RemoveAsync(CacheKeys.Route(routeCode));
        }

        public async Task InvalidateAllRoutesAsync()
        {
            await RemoveAsync(CacheKeys.RouteList);
            await RemoveByPatternAsync(CacheKeys.RoutePattern);
        }

        #endregion

        #region FlightType Cache Operations

        public async Task<IEnumerable<FlightTypeListDto>?> GetFlightTypeListAsync()
        {
            return await GetAsync<List<FlightTypeListDto>>(CacheKeys.FlightTypeList);
        }

        public async Task SetFlightTypeListAsync(IEnumerable<FlightTypeListDto> flightTypes)
        {
            await SetAsync(
                CacheKeys.FlightTypeList,
                flightTypes.ToList(),
                TimeSpan.FromHours(_settings.ListExpirationHours));
        }

        public async Task InvalidateAllFlightTypesAsync()
        {
            await RemoveAsync(CacheKeys.FlightTypeList);
        }

        #endregion
    }

}
