namespace FlightService.Domain.Enums;

/// <summary>
/// Uçuş durumu - Uçuşun yaşam döngüsü
/// </summary>
public enum FlightStatus
{
    /// <summary>
    /// Planlandı - Varsayılan durum, uçuş sisteme girildi
    /// </summary>
    Scheduled = 0,

    /// <summary>
    /// Onaylandı - Ekip ve uçak atandı
    /// </summary>
    Confirmed = 1,

    /// <summary>
    /// Gecikti - Planlanan kalkış saati geçti ama kalkmadı
    /// </summary>
    Delayed = 2,

    /// <summary>
    /// Kalktı - Uçak pistten havalandı (ATD kaydedildi)
    /// </summary>
    Departed = 3,

    /// <summary>
    /// Havada - Uçuş devam ediyor (opsiyonel durum)
    /// </summary>
    InFlight = 4,

    /// <summary>
    /// İniş yaptı - Uçak piste indi (ATA kaydedildi)
    /// </summary>
    Landed = 5,

    /// <summary>
    /// Tamamlandı - Yolcular indi, uçuş kapandı
    /// </summary>
    Completed = 6,

    /// <summary>
    /// İptal edildi - Uçuş gerçekleşmeyecek
    /// </summary>
    Cancelled = 7
}
