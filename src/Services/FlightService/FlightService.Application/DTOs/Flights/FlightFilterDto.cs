using FlightService.Domain.Enums;

namespace FlightService.Application.DTOs.Flights;

/// <summary>
/// Uçuş filtreleme parametreleri
/// GET /api/flights query string'i olarak kullanılır
/// </summary>
public class FlightFilterDto
{
    /// <summary>
    /// Sayfa numarası (varsayılan: 1)
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Sayfa boyutu (varsayılan: 20, maksimum: 100)
    /// </summary>
    public int PageSize { get; set; } = 20;

    /// <summary>
    /// Başlangıç tarihi filtresi
    /// </summary>
    public DateOnly? StartDate { get; set; }

    /// <summary>
    /// Bitiş tarihi filtresi
    /// </summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>
    /// Havayolu ID filtresi
    /// </summary>
    public Guid? AirlineId { get; set; }

    /// <summary>
    /// Kalkış istasyonu ID filtresi
    /// </summary>
    public Guid? OriginStationId { get; set; }

    /// <summary>
    /// Varış istasyonu ID filtresi
    /// </summary>
    public Guid? DestinationStationId { get; set; }

    /// <summary>
    /// Durum filtresi
    /// </summary>
    public FlightStatus? Status { get; set; }

    /// <summary>
    /// Uçuş tipi ID filtresi
    /// </summary>
    public Guid? FlightTypeId { get; set; }

    /// <summary>
    /// Arama terimi (uçuş no, havayolu kodu vb.)
    /// </summary>
    public string? SearchTerm { get; set; }

    /// <summary>
    /// Sadece gecikmeli uçuşlar
    /// </summary>
    public bool? DelayedOnly { get; set; }

    /// <summary>
    /// Sıralama alanı
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// Sıralama yönü (asc/desc)
    /// </summary>
    public string SortDirection { get; set; } = "asc";
}
