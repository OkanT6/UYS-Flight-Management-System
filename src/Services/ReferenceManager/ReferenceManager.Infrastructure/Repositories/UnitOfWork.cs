using Microsoft.EntityFrameworkCore.Storage;
using ReferenceManager.Domain.Interfaces;
using ReferenceManager.Infrastructure.Data;

namespace ReferenceManager.Infrastructure.Repositories;

/// <summary>
/// Unit of Work implementasyonu
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly ReferenceDbContext _context;
    private IDbContextTransaction? _transaction;

    // Lazy loading for repositories
    private IAirlineRepository? _airlines;
    private IStationRepository? _stations;
    private IAircraftTypeRepository? _aircraftTypes;
    private IRouteRepository? _routes;
    private IFlightTypeRepository? _flightTypes;

    public UnitOfWork(ReferenceDbContext context)
    {
        _context = context;
    }

    public IAirlineRepository Airlines =>
        _airlines ??= new AirlineRepository(_context);

    public IStationRepository Stations =>
        _stations ??= new StationRepository(_context);

    public IAircraftTypeRepository AircraftTypes =>
        _aircraftTypes ??= new AircraftTypeRepository(_context);

    public IRouteRepository Routes =>
        _routes ??= new RouteRepository(_context);

    public IFlightTypeRepository FlightTypes =>
        _flightTypes ??= new FlightTypeRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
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
