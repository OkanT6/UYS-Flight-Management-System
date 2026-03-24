namespace ReferenceManager.Domain.Interfaces;

/// <summary>
/// Unit of Work pattern interface
/// Tüm repository'leri tek bir transaction altında yönetir
/// </summary>
public interface IUnitOfWork : IDisposable
{
    #region Repositories

    /// <summary>
    /// Havayolu repository
    /// </summary>
    IAirlineRepository Airlines { get; }

    /// <summary>
    /// İstasyon repository
    /// </summary>
    IStationRepository Stations { get; }

    /// <summary>
    /// Uçak tipi repository
    /// </summary>
    IAircraftTypeRepository AircraftTypes { get; }

    /// <summary>
    /// Rota repository
    /// </summary>
    IRouteRepository Routes { get; }

    /// <summary>
    /// Uçuş tipi repository
    /// </summary>
    IFlightTypeRepository FlightTypes { get; }

    #endregion

    #region Transaction Operations

    /// <summary>
    /// Değişiklikleri veritabanına kaydet
    /// </summary>
    /// <returns>Etkilenen kayıt sayısı</returns>
    Task<int> SaveChangesAsync();

    /// <summary>
    /// Transaction başlat
    /// </summary>
    Task BeginTransactionAsync();

    /// <summary>
    /// Transaction'ı onayla (commit)
    /// </summary>
    Task CommitTransactionAsync();

    /// <summary>
    /// Transaction'ı geri al (rollback)
    /// </summary>
    Task RollbackTransactionAsync();

    #endregion
}
