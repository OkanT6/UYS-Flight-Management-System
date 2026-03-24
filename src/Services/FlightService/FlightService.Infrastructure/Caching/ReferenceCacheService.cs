using System.Text.Json;
using FlightService.Application.Interfaces.Caching;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace FlightService.Infrastructure.Caching;

/// <summary>
/// Redis'ten referans verileri okuma servisi (READ-ONLY)
/// Redis DB0 (Reference_Cache_DB) kullanılır
/// </summary>
public class ReferenceCacheService : IReferenceCacheService
{
    private readonly IDatabase _db;
    private readonly ILogger<ReferenceCacheService> _logger;

    // Tüm Deserialize işlemlerinde büyük/küçük harf duyarlılığını kaldıracak statik ayar
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public ReferenceCacheService(IConnectionMultiplexer redis, ILogger<ReferenceCacheService> logger)
    {
        _db = redis.GetDatabase(0);
        _logger = logger;
    }

    #region Airline Methods
    public async Task<AirlineCacheDto?> GetAirlineByIataCodeAsync(string iataCode)
    {
        try
        {
            var value = await _db.StringGetAsync("ref:airlines:active");
            if (!value.IsNullOrEmpty)
            {
                var items = JsonSerializer.Deserialize<List<AirlineCacheDto>>(value!, _jsonOptions);
                return items?.FirstOrDefault(a => a.IataCode != null && a.IataCode.Equals(iataCode, StringComparison.OrdinalIgnoreCase));
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting airline by IATA code: {IataCode}", iataCode);
            return null;
        }
    }

    public async Task<AirlineCacheDto?> GetAirlineByIdAsync(Guid id)
    {
        try
        {
            var value = await _db.StringGetAsync("ref:airlines:active");
            if (!value.IsNullOrEmpty)
            {
                var items = JsonSerializer.Deserialize<List<AirlineCacheDto>>(value!, _jsonOptions);
                return items?.FirstOrDefault(a => a.Id == id);
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting airline by ID: {Id}", id);
            return null;
        }
    }

    public async Task<IEnumerable<AirlineCacheDto>> GetAllActiveAirlinesAsync()
    {
        try
        {
            var value = await _db.StringGetAsync("ref:airlines:active");
            return value.IsNullOrEmpty ? Enumerable.Empty<AirlineCacheDto>()
                : JsonSerializer.Deserialize<IEnumerable<AirlineCacheDto>>(value!, _jsonOptions) ?? Enumerable.Empty<AirlineCacheDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active airlines");
            return Enumerable.Empty<AirlineCacheDto>();
        }
    }
    #endregion

    #region Station Methods
    public async Task<StationCacheDto?> GetStationByIcaoCodeAsync(string icaoCode)
    {
        try
        {
            var value = await _db.StringGetAsync("ref:stations:active");
            if (!value.IsNullOrEmpty)
            {
                var items = JsonSerializer.Deserialize<List<StationCacheDto>>(value!, _jsonOptions);
                return items?.FirstOrDefault(s => s.IcaoCode != null && s.IcaoCode.Equals(icaoCode, StringComparison.OrdinalIgnoreCase));
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting station by ICAO code: {IcaoCode}", icaoCode);
            return null;
        }
    }

    public async Task<StationCacheDto?> GetStationByIdAsync(Guid id)
    {
        try
        {
            var value = await _db.StringGetAsync("ref:stations:active");
            if (!value.IsNullOrEmpty)
            {
                var items = JsonSerializer.Deserialize<List<StationCacheDto>>(value!, _jsonOptions);
                return items?.FirstOrDefault(s => s.Id == id);
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting station by ID: {Id}", id);
            return null;
        }
    }

    public async Task<IEnumerable<StationCacheDto>> GetAllActiveStationsAsync()
    {
        try
        {
            var value = await _db.StringGetAsync("ref:stations:active");
            return value.IsNullOrEmpty ? Enumerable.Empty<StationCacheDto>()
                : JsonSerializer.Deserialize<IEnumerable<StationCacheDto>>(value!, _jsonOptions) ?? Enumerable.Empty<StationCacheDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active stations");
            return Enumerable.Empty<StationCacheDto>();
        }
    }
    #endregion

    #region AircraftType Methods
    public async Task<AircraftTypeCacheDto?> GetAircraftTypeByCodeAsync(string typeCode)
    {
        try
        {
            var value = await _db.StringGetAsync("ref:aircraft:active");
            if (!value.IsNullOrEmpty)
            {
                var items = JsonSerializer.Deserialize<List<AircraftTypeCacheDto>>(value!, _jsonOptions);
                return items?.FirstOrDefault(a => a.TypeCode != null && a.TypeCode.Equals(typeCode, StringComparison.OrdinalIgnoreCase));
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting aircraft type by code: {TypeCode}", typeCode);
            return null;
        }
    }

    public async Task<AircraftTypeCacheDto?> GetAircraftTypeByIdAsync(Guid id)
    {
        try
        {
            // Anahtar adı ref:aircraft:active olarak güncellendi
            var value = await _db.StringGetAsync("ref:aircraft:active");
            if (!value.IsNullOrEmpty)
            {
                var items = JsonSerializer.Deserialize<List<AircraftTypeCacheDto>>(value!, _jsonOptions);
                return items?.FirstOrDefault(a => a.Id == id);
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting aircraft type by ID: {Id}", id);
            return null;
        }
    }

    public async Task<IEnumerable<AircraftTypeCacheDto>> GetAllActiveAircraftTypesAsync()
    {
        try
        {
            // Anahtar adı ref:aircraft:active olarak güncellendi
            var value = await _db.StringGetAsync("ref:aircraft:active");
            return value.IsNullOrEmpty ? Enumerable.Empty<AircraftTypeCacheDto>()
                : JsonSerializer.Deserialize<IEnumerable<AircraftTypeCacheDto>>(value!, _jsonOptions) ?? Enumerable.Empty<AircraftTypeCacheDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active aircraft types");
            return Enumerable.Empty<AircraftTypeCacheDto>();
        }
    }
    #endregion

    #region FlightType Methods
    public async Task<FlightTypeCacheDto?> GetFlightTypeByCodeAsync(string code)
    {
        try
        {
            var value = await _db.StringGetAsync("ref:flighttypes:active");
            if (!value.IsNullOrEmpty)
            {
                var items = JsonSerializer.Deserialize<List<FlightTypeCacheDto>>(value!, _jsonOptions);
                return items?.FirstOrDefault(f => f.Code != null && f.Code.Equals(code, StringComparison.OrdinalIgnoreCase));
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting flight type by code: {Code}", code);
            return null;
        }
    }

    public async Task<FlightTypeCacheDto?> GetFlightTypeByIdAsync(Guid id)
    {
        try
        {
            var value = await _db.StringGetAsync("ref:flighttypes:active");
            if (!value.IsNullOrEmpty)
            {
                var items = JsonSerializer.Deserialize<List<FlightTypeCacheDto>>(value!, _jsonOptions);
                return items?.FirstOrDefault(f => f.Id == id);
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting flight type by ID: {Id}", id);
            return null;
        }
    }

    public async Task<IEnumerable<FlightTypeCacheDto>> GetAllActiveFlightTypesAsync()
    {
        try
        {
            var value = await _db.StringGetAsync("ref:flighttypes:active");
            return value.IsNullOrEmpty ? Enumerable.Empty<FlightTypeCacheDto>()
                : JsonSerializer.Deserialize<IEnumerable<FlightTypeCacheDto>>(value!, _jsonOptions) ?? Enumerable.Empty<FlightTypeCacheDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting active flight types");
            return Enumerable.Empty<FlightTypeCacheDto>();
        }
    }
    #endregion
}