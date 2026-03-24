using Microsoft.EntityFrameworkCore;
using ReferenceManager.Domain.Entities;
using ReferenceManager.Domain.Enums;
using ReferenceManager.Domain.Interfaces;
using ReferenceManager.Infrastructure.Data;


namespace ReferenceManager.Infrastructure.Repositories
{
    /// <summary>
    /// Station repository implementasyonu
    /// </summary>
    public class StationRepository : BaseRepository<Station>, IStationRepository
    {
        public StationRepository(ReferenceDbContext context) : base(context)
        {
        }

        public async Task<Station?> GetByIataCodeAsync(string iataCode)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.IataCode == iataCode);
        }

        public async Task<Station?> GetByIcaoCodeAsync(string icaoCode)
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

        public async Task<IEnumerable<Station>> GetByCountryAsync(string country)
        {
            return await _dbSet
                .Where(x => x.Status == EntityStatus.Active && x.Country == country)
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Station>> SearchByNameAsync(string searchTerm)
        {
            return await _dbSet
                .Where(x => x.Status == EntityStatus.Active &&
                           (x.Name.Contains(searchTerm) ||
                            x.IataCode.Contains(searchTerm) ||
                            x.IcaoCode.Contains(searchTerm) ||
                            (x.City != null && x.City.Contains(searchTerm))))
                .OrderBy(x => x.Name)
                .ToListAsync();
        }
    }

}
