using System.Linq.Expressions;
using FlightService.Domain.Entities;

namespace FlightService.Domain.Interfaces;

/// <summary>
/// Generic Repository Interface
/// Tüm entity'ler için ortak CRUD operasyonları
/// </summary>
/// <typeparam name="T">BaseEntity'den türeyen herhangi bir entity</typeparam>
public interface IRepository<T> where T : BaseEntity
{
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
    Task<IEnumerable<T>> GetAllActiveAsync();

    /// <summary>
    /// Koşula göre entity'leri getir
    /// </summary>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Koşula uyan ilk entity'yi getir
    /// </summary>
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Koşula uyan entity var mı kontrol et
    /// </summary>
    Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// Koşula uyan entity sayısı
    /// </summary>
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

    /// <summary>
    /// Yeni entity ekle
    /// </summary>
    Task<T> AddAsync(T entity);

    /// <summary>
    /// Çoklu entity ekle
    /// </summary>
    Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);

    /// <summary>
    /// Entity güncelle
    /// </summary>
    void Update(T entity);

    /// <summary>
    /// Entity sil (fiziksel)
    /// </summary>
    void Delete(T entity);

    /// <summary>
    /// Entity sil (soft delete - Status = Passive)
    /// </summary>
    void SoftDelete(T entity);
}
