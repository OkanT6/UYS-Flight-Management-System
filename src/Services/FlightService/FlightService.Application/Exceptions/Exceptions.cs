namespace FlightService.Application.Exceptions;

/// <summary>
/// Kayıt bulunamadı hatası (404)
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
    public NotFoundException(string entityName, object id)
        : base($"{entityName} bulunamadı: {id}") { }
}

/// <summary>
/// Validasyon hatası (400)
/// </summary>
public class ValidationException : Exception
{
    public Dictionary<string, string[]> Errors { get; }

    public ValidationException(string message) : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(Dictionary<string, string[]> errors)
        : base("Doğrulama hataları oluştu")
    {
        Errors = errors;
    }
}

/// <summary>
/// Tekrarlayan kayıt hatası (409)
/// </summary>
public class DuplicateException : Exception
{
    public DuplicateException(string message) : base(message) { }
}

/// <summary>
/// İş kuralı hatası (400)
/// </summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

/// <summary>
/// Referans veri hatası (400)
/// Redis'te referans verisi bulunamadığında fırlatılır
/// </summary>
public class ReferenceDataException : Exception
{
    public string ReferenceType { get; }
    public string? Identifier { get; }

    public ReferenceDataException(string referenceType, string? identifier = null)
        : base($"{referenceType} referans verisi bulunamadı{(identifier != null ? $": {identifier}" : "")}")
    {
        ReferenceType = referenceType;
        Identifier = identifier;
    }
}

/// <summary>
/// Eşzamanlılık hatası (409)
/// Versiyon uyuşmazlığında fırlatılır
/// </summary>
public class ConcurrencyException : Exception
{
    public ConcurrencyException(string message) : base(message) { }
    public ConcurrencyException()
        : base("Kayıt başka bir kullanıcı tarafından güncellenmiş. Lütfen sayfayı yenileyip tekrar deneyin.") { }
}
