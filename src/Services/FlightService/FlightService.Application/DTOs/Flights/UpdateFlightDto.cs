namespace FlightService.Application.DTOs.Flights;

/// <summary>
/// Uçuş güncelleme DTO'su
/// PUT /api/flights/{id} body'si olarak kullanılır
/// 
/// NOT: Sadece değiştirilebilir alanlar burada.
/// FlightNumber, AirlineId, FlightDate değiştirilemez!
/// </summary>
public class UpdateFlightDto
{
    /// <summary>
    /// Uçak tipi ID (değiştirilebilir)
    /// Örnek: Uçak tipi değişikliği (A320 → B738)
    /// </summary>
    public Guid? AircraftTypeId { get; set; }

    /// <summary>
    /// Planlanan kalkış zamanı (STD)
    /// Gecikme öncesi revize için
    /// </summary>
    public TimeOnly? ScheduledDepartureTime { get; set; }

    /// <summary>
    /// Planlanan varış zamanı (STA)
    /// </summary>
    public TimeOnly? ScheduledArrivalTime { get; set; }

    /// <summary>
    /// Tahmini kalkış zamanı (ETD)
    /// Gecikme durumunda güncellenir
    /// </summary>
    public DateTime? EstimatedDepartureTime { get; set; }

    /// <summary>
    /// Tahmini varış zamanı (ETA)
    /// </summary>
    public DateTime? EstimatedArrivalTime { get; set; }

    /// <summary>
    /// Uçuş tipi ID
    /// </summary>
    public Guid? FlightTypeId { get; set; }

    /// <summary>
    /// Açıklama/Not
    /// </summary>
    public string? Remarks { get; set; }
}
