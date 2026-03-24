namespace FlightService.Application.DTOs.Flights;

/// <summary>
/// Yeni uçuş oluşturma DTO'su
/// POST /api/flights body'si olarak kullanılır
/// </summary>
public class CreateFlightDto
{
    /// <summary>
    /// Uçuş numarası (sadece rakam kısmı)
    /// Örnek: "1234" (havayolu kodu ayrı)
    /// Kural: 1-4 rakam
    /// </summary>
    public string FlightNumber { get; set; } = null!;

    /// <summary>
    /// Havayolu ID (ReferenceManager'dan)
    /// UI'da dropdown/combobox ile seçilir
    /// </summary>
    public Guid AirlineId { get; set; }

    /// <summary>
    /// Uçak tipi ID (ReferenceManager'dan)
    /// UI'da dropdown/combobox ile seçilir
    /// </summary>
    public Guid AircraftTypeId { get; set; }

    /// <summary>
    /// Kalkış istasyonu ID (ReferenceManager'dan)
    /// UI'da autocomplete ile seçilir (ICAO kodu aranır)
    /// </summary>
    public Guid OriginStationId { get; set; }

    /// <summary>
    /// Varış istasyonu ID (ReferenceManager'dan)
    /// UI'da autocomplete ile seçilir
    /// Kural: OriginStationId != DestinationStationId
    /// </summary>
    public Guid DestinationStationId { get; set; }

    /// <summary>
    /// Uçuş tarihi
    /// Format: yyyy-MM-dd
    /// Kural: >= Bugün
    /// </summary>
    public DateOnly FlightDate { get; set; }

    /// <summary>
    /// Planlanan kalkış zamanı (STD)
    /// Format: HH:mm (24 saat)
    /// </summary>
    public TimeOnly ScheduledDepartureTime { get; set; }

    /// <summary>
    /// Planlanan varış zamanı (STA)
    /// Format: HH:mm (24 saat)
    /// </summary>
    public TimeOnly ScheduledArrivalTime { get; set; }

    /// <summary>
    /// Uçuş tipi ID (ReferenceManager'dan)
    /// UI'da radio button ile seçilir (PAX/CGO/POS)
    /// </summary>
    public Guid FlightTypeId { get; set; }

    /// <summary>
    /// Açıklama/Not (opsiyonel)
    /// </summary>
    public string? Remarks { get; set; }
}
