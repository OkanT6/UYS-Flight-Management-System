using System.Linq.Expressions;
using ReferenceManager.Domain.Entities;

namespace ReferenceManager.Domain.Interfaces;

/// <summary>
/// Generic repository interface - Tüm CRUD operasyonlarını tanımlar
/// </summary>
/// <typeparam name="T">BaseEntity'den türeyen entity tipi</typeparam>
public interface IRepository<T> where T : BaseEntity
{
    #region Query Operations

    /// <summary>
    /// ID ile entity getir
    /// </summary>
    Task<T?> GetByIdAsync(Guid id);

    /// <summary>
    /// Tüm entity'leri getir (aktif + pasif)
    /// </summary>
    Task<IEnumerable<T>> GetAllAsync();

    /// <summary>
    /// Sadece aktif entity'leri getir
    /// </summary>
    Task<IEnumerable<T>> GetActiveAsync();

    /// <summary>
    /// Belirtilen koşula göre entity'leri getir
    /// </summary>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Belirtilen koşula uyan ilk entity'yi getir
    /// </summary>
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Belirtilen koşula uyan entity var mı kontrol et
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Belirtilen koşula uyan entity sayısını getir
    /// </summary>
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

    #endregion

    #region Paging Operations

    /// <summary>
    /// Sayfalı liste getir
    /// </summary>
    /// <param name="pageNumber">Sayfa numarası (1'den başlar)</param>
    /// <param name="pageSize">Sayfa başına kayıt sayısı</param>
    /// <param name="predicate">Filtreleme koşulu (opsiyonel)</param>
    /// <param name="orderBy">Sıralama alanı (opsiyonel)</param>
    /// <param name="ascending">Artan sıralama mı? (varsayılan: true)</param>
    /// <returns>Entity listesi ve toplam kayıt sayısı</returns>
    Task<(IEnumerable<T> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Expression<Func<T, bool>>? predicate = null,
        Expression<Func<T, object>>? orderBy = null,
        bool ascending = true);

    #endregion

    #region Command Operations

    /// <summary>
    /// Yeni entity ekle
    /// </summary>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Entity güncelle
    /// </summary>
    Task UpdateAsync(T entity);

    /// <summary>
    /// Entity sil (hard delete)
    /// </summary>
    Task DeleteAsync(T entity);

    /// <summary>
    /// Entity'yi pasife çek (soft delete)
    /// </summary>
    Task SoftDeleteAsync(Guid id);

    #endregion
}
