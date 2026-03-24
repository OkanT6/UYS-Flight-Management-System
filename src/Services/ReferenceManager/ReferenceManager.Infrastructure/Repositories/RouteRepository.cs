using Microsoft.EntityFrameworkCore;
using ReferenceManager.Domain.Entities;
using ReferenceManager.Domain.Enums;
using ReferenceManager.Domain.Interfaces;
using ReferenceManager.Infrastructure.Data;


namespace ReferenceManager.Infrastructure.Repositories
{
    /// <summary>
    /// Route repository implementasyonu
    /// </summary>
    public class RouteRepository : BaseRepository<Route>, IRouteRepository
    {
        public RouteRepository(ReferenceDbContext context) : base(context)
        {
        }

        public async Task<Route?> GetByStationsAsync(Guid originId, Guid destinationId)
        {
            return await _dbSet.FirstOrDefaultAsync(x =>
                x.OriginStationId == originId &&
                x.DestinationStationId == destinationId);
        }

        public async Task<Route?> GetByRouteCodeAsync(string routeCode)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.RouteCode == routeCode);
        }

        public async Task<bool> RouteExistsAsync(Guid originId, Guid destinationId, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(x =>
                x.OriginStationId == originId &&
                x.DestinationStationId == destinationId &&
                (excludeId == null || x.Id != excludeId));
        }

        public async Task<IEnumerable<Route>> GetByOriginAsync(Guid originStationId)
        {
            return await _dbSet
                .Include(x => x.OriginStation)
                .Include(x => x.DestinationStation)
                .Where(x => x.Status == EntityStatus.Active && x.OriginStationId == originStationId)
                .OrderBy(x => x.RouteCode)
                .ToListAsync();
        }

        public async Task<IEnumerable<Route>> GetByDestinationAsync(Guid destinationStationId)
        {
            return await _dbSet
                .Include(x => x.OriginStation)
                .Include(x => x.DestinationStation)
                .Where(x => x.Status == EntityStatus.Active && x.DestinationStationId == destinationStationId)
                .OrderBy(x => x.RouteCode)
                .ToListAsync();
        }

        public async Task<Route?> GetWithStationsAsync(Guid id)
        {
            return await _dbSet
                .Include(x => x.OriginStation)
                .Include(x => x.DestinationStation)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<IEnumerable<Route>> GetAllWithStationsAsync()
        {
            return await _dbSet
                .Include(x => x.OriginStation)
                .Include(x => x.DestinationStation)
                .OrderBy(x => x.RouteCode)
                .ToListAsync();
        }
    }

}
