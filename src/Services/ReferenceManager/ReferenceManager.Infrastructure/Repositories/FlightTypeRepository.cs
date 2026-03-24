using Microsoft.EntityFrameworkCore;
using ReferenceManager.Domain.Entities;
using ReferenceManager.Domain.Enums;
using ReferenceManager.Domain.Interfaces;
using ReferenceManager.Infrastructure.Data;


namespace ReferenceManager.Infrastructure.Repositories
{
    /// <summary>
    /// FlightType repository implementasyonu
    /// </summary>
    public class FlightTypeRepository : BaseRepository<FlightType>, IFlightTypeRepository
    {
        public FlightTypeRepository(ReferenceDbContext context) : base(context)
        {
        }

        public async Task<FlightType?> GetByCodeAsync(string code)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.Code == code);
        }

        public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(x =>
                x.Code == code &&
                (excludeId == null || x.Id != excludeId));
        }

        public async Task<IEnumerable<FlightType>> GetAllOrderedAsync()
        {
            return await _dbSet
                .Where(x => x.Status == EntityStatus.Active)
                .OrderBy(x => x.SortOrder)
                .ToListAsync();
        }
    }
}
