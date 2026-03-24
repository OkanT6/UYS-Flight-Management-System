namespace FlightService.Application.DTOs.Common;

/// <summary>
/// Sayfalanmış sonuç DTO'su
/// Liste endpoint'lerinde kullanılır
/// </summary>
/// <typeparam name="T">Liste item tipi</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// Sayfa içeriği
    /// </summary>
    public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();

    /// <summary>
    /// Toplam kayıt sayısı (tüm sayfalar)
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// Mevcut sayfa numarası (1'den başlar)
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Sayfa başına kayıt sayısı
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Toplam sayfa sayısı
    /// </summary>
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

    /// <summary>
    /// Önceki sayfa var mı?
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1;

    /// <summary>
    /// Sonraki sayfa var mı?
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;
}
