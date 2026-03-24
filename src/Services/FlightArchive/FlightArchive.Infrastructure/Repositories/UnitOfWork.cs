using FlightArchive.Domain.Interfaces;
using FlightArchive.Infrastructure.Data;

namespace FlightArchive.Infrastructure.Repositories;

/// <summary>
/// Unit of Work implementasyonu
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ArchiveDbContext _context;
    private IArchiveRepository? _archives;

    public UnitOfWork(ArchiveDbContext context)
    {
        _context = context;
    }

    public IArchiveRepository Archives => _archives ??= new ArchiveRepository(_context);

    public async Task<int> CommitAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
