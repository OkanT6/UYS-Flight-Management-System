using FlightService.Domain.Enums;

namespace FlightService.Domain.Entities;

/// <summary>
/// Uçuş entity'si - Ana veri modeli
/// 
/// ÖNEMLİ NOTLAR:
/// 1. FlightTypeId → ReferenceManager'dan gelir (enum DEĞİL, referans veri!)
/// 2. Denormalize alanlar (AirlineIataCode, OriginIcaoCode, FlightTypeCode vs.)
///    → Arşivleme ve raporlama için, referans değişse bile bu değerler korunur
/// 3. Computed Properties → Veritabanına kaydedilmez, hesaplanır
/// </summary>
public class Flight : BaseEntity
{
    #region Uçuş Bilgileri

    /// <summary>
    /// Uçuş numarası - Sadece rakam kısmı
    /// Örnek: "1234" (havayolu kodu ayrı tutulur)
    /// Format: 1-4 rakam
    /// </summary>
    public string FlightNumber { get; set; } = null!;

    /// <summary>
    /// Havayolu ID (ReferenceManager'dan - Redis üzerinden doğrulanır)
    /// </summary>
    public Guid AirlineId { get; set; }

    /// <summary>
    /// Havayolu IATA kodu - Denormalize alan
    /// Örnek: "TK", "PC", "XQ"
    /// Bu alan raporlama ve arşivleme için saklanır
    /// </summary>
    public string AirlineIataCode { get; set; } = null!;

    /// <summary>
    /// Uçak tipi ID (ReferenceManager'dan)
    /// </summary>
    public Guid AircraftTypeId { get; set; }

    /// <summary>
    /// Uçak tipi kodu - Denormalize alan
    /// Örnek: "A320", "B738", "A20N"
    /// </summary>
    public string AircraftTypeCode { get; set; } = null!;

    #endregion

    #region Rota Bilgileri

    /// <summary>
    /// Kalkış istasyonu ID (ReferenceManager'dan)
    /// </summary>
    public Guid OriginStationId { get; set; }

    /// <summary>
    /// Kalkış istasyonu ICAO kodu - Denormalize alan
    /// Örnek: "LTFM" (İstanbul), "LTBA" (Atatürk)
    /// </summary>
    public string OriginIcaoCode { get; set; } = null!;

    /// <summary>
    /// Varış istasyonu ID (ReferenceManager'dan)
    /// </summary>
    public Guid DestinationStationId { get; set; }

    /// <summary>
    /// Varış istasyonu ICAO kodu - Denormalize alan
    /// Örnek: "EGLL" (Londra Heathrow)
    /// NOT: Origin != Destination olmalı
    /// </summary>
    public string DestinationIcaoCode { get; set; } = null!;

    #endregion

    #region Zaman Bilgileri

    /// <summary>
    /// Uçuş tarihi
    /// Format: yyyy-MM-dd
    /// Kural: >= Bugün (geçmiş tarih girilemez)
    /// </summary>
    public DateOnly FlightDate { get; set; }

    /// <summary>
    /// Planlanan kalkış zamanı (STD - Scheduled Time of Departure)
    /// Format: HH:mm (24 saat)
    /// </summary>
    public TimeOnly ScheduledDepartureTime { get; set; }

    /// <summary>
    /// Planlanan varış zamanı (STA - Scheduled Time of Arrival)
    /// Format: HH:mm (24 saat)
    /// NOT: Ertesi güne geçebilir (STA < STD ise)
    /// </summary>
    public TimeOnly ScheduledArrivalTime { get; set; }

    /// <summary>
    /// Gerçek kalkış zamanı (ATD - Actual Time of Departure)
    /// Uçak kalktığında OCC tarafından girilir
    /// </summary>
    public DateTime? ActualDepartureTime { get; set; }

    /// <summary>
    /// Gerçek varış zamanı (ATA - Actual Time of Arrival)
    /// Uçak indiğinde OCC tarafından girilir
    /// </summary>
    public DateTime? ActualArrivalTime { get; set; }

    /// <summary>
    /// Tahmini kalkış zamanı (ETD - Estimated Time of Departure)
    /// Gecikme durumunda güncellenir
    /// </summary>
    public DateTime? EstimatedDepartureTime { get; set; }

    /// <summary>
    /// Tahmini varış zamanı (ETA - Estimated Time of Arrival)
    /// Gecikme veya rota değişikliğinde güncellenir
    /// </summary>
    public DateTime? EstimatedArrivalTime { get; set; }

    #endregion

    #region Durum ve Tip

    /// <summary>
    /// Uçuş durumu
    /// Varsayılan: Scheduled
    /// Geçişler: Scheduled → Confirmed → Departed → Landed → Completed
    /// </summary>
    public FlightStatus FlightStatus { get; set; } = FlightStatus.Scheduled;

    /// <summary>
    /// Uçuş tipi ID (ReferenceManager'dan - REFERANS VERİ!)
    /// NOT: Bu enum DEĞİL, referans veri olarak tutulur
    /// </summary>
    public Guid FlightTypeId { get; set; }

    /// <summary>
    /// Uçuş tipi kodu - Denormalize alan
    /// Örnek: "PAX" (Yolcu), "CGO" (Kargo), "POS" (Pozisyon)
    /// </summary>
    public string FlightTypeCode { get; set; } = "PAX";

    #endregion

    #region Ek Bilgiler

    /// <summary>
    /// Açıklama/Not
    /// İptal nedeni, gecikme açıklaması vb.
    /// </summary>
    public string? Remarks { get; set; }

    /// <summary>
    /// Versiyon numarası (Optimistic Locking için)
    /// Her güncelleme +1 artar
    /// Eşzamanlı güncelleme çakışmasını önler
    /// </summary>
    public int Version { get; set; } = 1;

    #endregion

    #region Computed Properties (Veritabanına kaydedilmez)

    /// <summary>
    /// Tam uçuş kodu (Airline IATA + Flight Number)
    /// Örnek: "TK1234", "PC2001"
    /// </summary>
    public string FullFlightCode => $"{AirlineIataCode}{FlightNumber}";

    /// <summary>
    /// Planlanan kalkış DateTime (UTC)
    /// FlightDate + ScheduledDepartureTime birleşimi
    /// </summary>
    public DateTime ScheduledDepartureDateTime =>
        FlightDate.ToDateTime(ScheduledDepartureTime, DateTimeKind.Utc);

    /// <summary>
    /// Planlanan varış DateTime (UTC)
    /// Eğer STA < STD ise ertesi gün olarak hesaplanır
    /// Örnek: STD=23:00, STA=02:00 → Ertesi gün 02:00
    /// </summary>
    public DateTime ScheduledArrivalDateTime
    {
        get
        {
            var arrivalDate = FlightDate;
            // Varış saati kalkış saatinden küçükse ertesi gün
            if (ScheduledArrivalTime < ScheduledDepartureTime)
            {
                arrivalDate = FlightDate.AddDays(1);
            }
            return arrivalDate.ToDateTime(ScheduledArrivalTime, DateTimeKind.Utc);
        }
    }

    /// <summary>
    /// Gecikme süresi (dakika)
    /// Gerçek kalkış - Planlanan kalkış farkı
    /// null: Henüz kalkmadı, 0: Zamanında, >0: Gecikmeli
    /// </summary>
    public int? DelayMinutes
    {
        get
        {
            if (ActualDepartureTime == null) return null;
            var delay = (ActualDepartureTime.Value - ScheduledDepartureDateTime).TotalMinutes;
            return delay > 0 ? (int)delay : 0;
        }
    }

    /// <summary>
    /// Uçuş süresi (dakika) - Planlanan
    /// </summary>
    public int PlannedDurationMinutes =>
        (int)(ScheduledArrivalDateTime - ScheduledDepartureDateTime).TotalMinutes;

    #endregion
}
