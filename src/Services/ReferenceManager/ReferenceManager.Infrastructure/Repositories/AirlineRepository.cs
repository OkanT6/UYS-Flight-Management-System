using Microsoft.EntityFrameworkCore;
using ReferenceManager.Domain.Entities;
using ReferenceManager.Domain.Enums;
using ReferenceManager.Domain.Interfaces;
using ReferenceManager.Infrastructure.Data;


namespace ReferenceManager.Infrastructure.Repositories
{
    /// <summary>
    /// Airline repository implementasyonu
    /// </summary>
    public class AirlineRepository : BaseRepository<Airline>, IAirlineRepository
    {
        public AirlineRepository(ReferenceDbContext context) : base(context)
        {
        }

        public async Task<Airline?> GetByIataCodeAsync(string iataCode)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.IataCode == iataCode);
            
        }

        public async Task<Airline?> GetByIcaoCodeAsync(string icaoCode)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.IcaoCode == icaoCode);
        }

        public async Task<bool> IataCodeExistsAsync(string iataCode, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(x =>
                x.IataCode == iataCode &&
                (excludeId == null || x.Id != excludeId));
        }

        public async Task<bool> IcaoCodeExistsAsync(string icaoCode, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(x =>
                x.IcaoCode == icaoCode &&
                (excludeId == null || x.Id != excludeId));
        }

        public async Task<IEnumerable<Airline>> SearchByNameAsync(string searchTerm)
        {
            return await _dbSet
                .Where(x => x.Status == EntityStatus.Active &&
                           (x.Name.Contains(searchTerm) ||
                            x.IataCode.Contains(searchTerm) ||
                            x.IcaoCode.Contains(searchTerm)))
                .OrderBy(x => x.Name)
                .ToListAsync();
        }
    }

}
