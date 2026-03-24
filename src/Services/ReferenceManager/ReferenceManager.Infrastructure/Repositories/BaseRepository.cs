using Microsoft.EntityFrameworkCore;
using ReferenceManager.Domain.Entities;
using ReferenceManager.Domain.Enums;
using ReferenceManager.Domain.Interfaces;
using ReferenceManager.Infrastructure.Data;
using System.Linq.Expressions;


namespace ReferenceManager.Infrastructure.Repositories
{
    /// <summary>
    /// Generic repository base implementasyonu
    /// </summary>
    public class BaseRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly ReferenceDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(ReferenceDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        #region Query Operations

        public virtual async Task<T?> GetByIdAsync(Guid id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<IEnumerable<T>> GetActiveAsync()
        {
            return await _dbSet.Where(x => x.Status == EntityStatus.Active).ToListAsync();
        }

        public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate);
        }

        public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

        public virtual async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        {
            return predicate == null
                ? await _dbSet.CountAsync()
                : await _dbSet.CountAsync(predicate);
        }

        #endregion

        #region Paging Operations

        public virtual async Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>>? predicate = null,
            Expression<Func<T, object>>? orderBy = null,
            bool ascending = true)
        {
            IQueryable<T> query = _dbSet;

            // Filtre uygula
            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            // Toplam sayıyı al
            var totalCount = await query.CountAsync();

            // Sıralama uygula
            if (orderBy != null)
            {
                query = ascending
                    ? query.OrderBy(orderBy)
                    : query.OrderByDescending(orderBy);
            }
            else
            {
                query = query.OrderBy(x => x.CreatedAt);
            }

            // Sayfalama uygula
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        #endregion

        #region Command Operations

        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }

        public virtual Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }

        public virtual Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }

        public virtual async Task SoftDeleteAsync(Guid id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                entity.Status = EntityStatus.Passive;
                entity.UpdatedAt = DateTime.UtcNow;
                _dbSet.Update(entity);
            }
        }

        #endregion
    }
}
