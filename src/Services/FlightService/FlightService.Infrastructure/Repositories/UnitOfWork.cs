using FlightService.Domain.Interfaces;
using FlightService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace FlightService.Infrastructure.Repositories;

/// <summary>
/// Unit of Work implementasyonu
/// Transaction yönetimi ve repository erişimi
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly FlightDbContext _context;
    private IDbContextTransaction? _transaction;
    private IFlightRepository? _flights;

    public UnitOfWork(FlightDbContext context)
    {
        _context = context;
    }

    public IFlightRepository Flights => _flights ??= new FlightRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
