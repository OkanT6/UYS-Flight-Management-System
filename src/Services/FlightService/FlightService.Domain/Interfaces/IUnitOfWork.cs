namespace FlightService.Domain.Interfaces;

/// <summary>
/// Unit of Work Pattern Interface
/// Transaction yönetimi ve repository erişimi
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Flight Repository
    /// </summary>
    IFlightRepository Flights { get; }

    /// <summary>
    /// Değişiklikleri kaydet
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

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
}
