namespace FlightService.Application.DTOs.Flights;

/// <summary>
/// Toplu uçuş import DTO'su
/// CSV/XLSX dosyasından okunan her satır için kullanılır
/// </summary>
public class BulkImportFlightDto
{
    /// <summary>
    /// Satır numarası (hata raporlaması için)
    /// </summary>
    public int RowNumber { get; set; }

    /// <summary>
    /// Havayolu IATA kodu (2 harf)
    /// Örnek: "TK", "PC"
    /// </summary>
    public string AirlineIataCode { get; set; } = null!;

    /// <summary>
    /// Uçuş numarası
    /// Örnek: "1234"
    /// </summary>
    public string FlightNumber { get; set; } = null!;

    /// <summary>
    /// Uçak tipi kodu
    /// Örnek: "A320", "B738"
    /// </summary>
    public string AircraftTypeCode { get; set; } = null!;

    /// <summary>
    /// Kalkış istasyonu ICAO kodu
    /// Örnek: "LTFM"
    /// </summary>
    public string OriginIcaoCode { get; set; } = null!;

    /// <summary>
    /// Varış istasyonu ICAO kodu
    /// Örnek: "EGLL"
    /// </summary>
    public string DestinationIcaoCode { get; set; } = null!;

    /// <summary>
    /// Uçuş tarihi (yyyy-MM-dd formatında)
    /// </summary>
    public string FlightDate { get; set; } = null!;

    /// <summary>
    /// STD (HH:mm formatında)
    /// </summary>
    public string ScheduledDepartureTime { get; set; } = null!;

    /// <summary>
    /// STA (HH:mm formatında)
    /// </summary>
    public string ScheduledArrivalTime { get; set; } = null!;

    /// <summary>
    /// Uçuş tipi kodu (PAX/CGO/POS)
    /// Varsayılan: PAX
    /// </summary>
    public string FlightTypeCode { get; set; } = "PAX";

    /// <summary>
    /// Not
    /// </summary>
    public string? Remarks { get; set; }
}

/// <summary>
/// Toplu import sonucu
/// </summary>
public class BulkImportResultDto
{
    /// <summary>
    /// Toplam satır sayısı
    /// </summary>
    public int TotalRows { get; set; }

    /// <summary>
    /// Başarılı kayıt sayısı
    /// </summary>
    public int SuccessCount { get; set; }

    /// <summary>
    /// Hatalı kayıt sayısı
    /// </summary>
    public int FailedCount { get; set; }

    /// <summary>
    /// Hata detayları
    /// </summary>
    public List<BulkImportErrorDto> Errors { get; set; } = new();
}

/// <summary>
/// Import hatası detayı
/// </summary>
public class BulkImportErrorDto
{
    /// <summary>
    /// Satır numarası
    /// </summary>
    public int RowNumber { get; set; }

    /// <summary>
    /// Hatalı alan adı
    /// </summary>
    public string Field { get; set; } = null!;

    /// <summary>
    /// Hata mesajı
    /// </summary>
    public string Error { get; set; } = null!;

    /// <summary>
    /// Hatalı değer
    /// </summary>
    public string? Value { get; set; }
}
