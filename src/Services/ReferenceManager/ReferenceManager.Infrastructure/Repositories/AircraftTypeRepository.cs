using Microsoft.EntityFrameworkCore;
using ReferenceManager.Domain.Entities;
using ReferenceManager.Domain.Enums;
using ReferenceManager.Domain.Interfaces;
using ReferenceManager.Infrastructure.Data;


namespace ReferenceManager.Infrastructure.Repositories
{
    /// <summary>
    /// AircraftType repository implementasyonu
    /// </summary>
    public class AircraftTypeRepository : BaseRepository<AircraftType>, IAircraftTypeRepository
    {
        public AircraftTypeRepository(ReferenceDbContext context) : base(context)
        {
        }

        public async Task<AircraftType?> GetByTypeCodeAsync(string typeCode)
        {
            return await _dbSet.FirstOrDefaultAsync(x => x.TypeCode == typeCode);
        }

        public async Task<bool> TypeCodeExistsAsync(string typeCode, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(x =>
                x.TypeCode == typeCode &&
                (excludeId == null || x.Id != excludeId));
        }

        public async Task<IEnumerable<AircraftType>> GetByManufacturerAsync(string manufacturer)
        {
            return await _dbSet
                .Where(x => x.Status == EntityStatus.Active && x.Manufacturer == manufacturer)
                .OrderBy(x => x.TypeCode)
                .ToListAsync();
        }

        public async Task<IEnumerable<AircraftType>> SearchByModelAsync(string searchTerm)
        {
            return await _dbSet
                .Where(x => x.Status == EntityStatus.Active &&
                           (x.TypeCode.Contains(searchTerm) ||
                            x.Model.Contains(searchTerm) ||
                            x.Manufacturer.Contains(searchTerm)))
                .OrderBy(x => x.TypeCode)
                .ToListAsync();
        }
    }
}
