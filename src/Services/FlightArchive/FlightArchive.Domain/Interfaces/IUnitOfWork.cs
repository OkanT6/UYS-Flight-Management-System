namespace FlightArchive.Domain.Interfaces;

/// <summary>
/// Unit of Work pattern interface
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IArchiveRepository Archives { get; }
    Task<int> CommitAsync();
}
