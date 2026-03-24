namespace FlightService.Application.Interfaces.Caching;

/// <summary>
/// Redis'ten referans verileri okuma servisi
/// 
/// ÖNEMLİ: Bu servis READ-ONLY'dir!
/// FlightService referans verilerini sadece okur, yazmaz.
/// Yazma işlemi ReferenceManager'ın sorumluluğundadır.
/// 
/// Redis DB0 (Reference_Cache_DB) kullanılır.
/// </summary>
public interface IReferenceCacheService
{
    #region Airline

    /// <summary>
    /// Havayolu bilgisini IATA kodu ile getir
    /// Key: ref:airline:{iataCode}
    /// </summary>
    Task<AirlineCacheDto?> GetAirlineByIataCodeAsync(string iataCode);

    /// <summary>
    /// Havayolu bilgisini ID ile getir
    /// Key: ref:airline:id:{id}
    /// </summary>
    Task<AirlineCacheDto?> GetAirlineByIdAsync(Guid id);

    /// <summary>
    /// Tüm aktif havayollarını getir
    /// Key: ref:airlines:active
    /// </summary>
    Task<IEnumerable<AirlineCacheDto>> GetAllActiveAirlinesAsync();

    #endregion

    #region Station

    /// <summary>
    /// İstasyon bilgisini ICAO kodu ile getir
    /// Key: ref:station:{icaoCode}
    /// </summary>
    Task<StationCacheDto?> GetStationByIcaoCodeAsync(string icaoCode);

    /// <summary>
    /// İstasyon bilgisini ID ile getir
    /// </summary>
    Task<StationCacheDto?> GetStationByIdAsync(Guid id);

    /// <summary>
    /// Tüm aktif istasyonları getir
    /// </summary>
    Task<IEnumerable<StationCacheDto>> GetAllActiveStationsAsync();

    #endregion

    #region AircraftType

    /// <summary>
    /// Uçak tipi bilgisini kod ile getir
    /// Key: ref:aircrafttype:{typeCode}
    /// </summary>
    Task<AircraftTypeCacheDto?> GetAircraftTypeByCodeAsync(string typeCode);

    /// <summary>
    /// Uçak tipi bilgisini ID ile getir
    /// </summary>
    Task<AircraftTypeCacheDto?> GetAircraftTypeByIdAsync(Guid id);

    /// <summary>
    /// Tüm aktif uçak tiplerini getir
    /// </summary>
    Task<IEnumerable<AircraftTypeCacheDto>> GetAllActiveAircraftTypesAsync();

    #endregion

    #region FlightType

    /// <summary>
    /// Uçuş tipi bilgisini kod ile getir
    /// Key: ref:flighttype:{code}
    /// </summary>
    Task<FlightTypeCacheDto?> GetFlightTypeByCodeAsync(string code);

    /// <summary>
    /// Uçuş tipi bilgisini ID ile getir
    /// </summary>
    Task<FlightTypeCacheDto?> GetFlightTypeByIdAsync(Guid id);

    /// <summary>
    /// Tüm aktif uçuş tiplerini getir
    /// </summary>
    Task<IEnumerable<FlightTypeCacheDto>> GetAllActiveFlightTypesAsync();

    #endregion
}

#region Cache DTOs

/// <summary>
/// Havayolu cache DTO
/// </summary>
public class AirlineCacheDto
{
    public Guid Id { get; set; }
    public string IataCode { get; set; } = null!;
    public string IcaoCode { get; set; } = null!;
    public string Name { get; set; } = null!;

    // Varsayılan olarak true atandı
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// İstasyon cache DTO
/// </summary>
public class StationCacheDto
{
    public Guid Id { get; set; }
    public string IcaoCode { get; set; } = null!;
    public string IataCode { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Country { get; set; } = null!;
    public string? City { get; set; }

    // Varsayılan olarak true atandı
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Uçak tipi cache DTO
/// </summary>
public class AircraftTypeCacheDto
{
    public Guid Id { get; set; }
    public string TypeCode { get; set; } = null!;
    public string Model { get; set; } = null!;
    public string Manufacturer { get; set; } = null!;
    public int SeatCapacity { get; set; }
    // Varsayılan olarak true atandı
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Uçuş tipi cache DTO
/// </summary>
public class FlightTypeCacheDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = null!;      // PAX, CGO, POS
    public string Name { get; set; } = null!;       // Passenger, Cargo, Positioning
    public string? Description { get; set; }
    // Varsayılan olarak true atandı
    public bool IsActive { get; set; } = true;
}

#endregion
