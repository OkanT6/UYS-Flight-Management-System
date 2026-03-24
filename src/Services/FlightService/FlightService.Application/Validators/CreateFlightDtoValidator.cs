using FluentValidation;
using FlightService.Application.DTOs.Flights;

namespace FlightService.Application.Validators;

/// <summary>
/// CreateFlightDto doğrulayıcısı
/// </summary>
public class CreateFlightDtoValidator : AbstractValidator<CreateFlightDto>
{
    public CreateFlightDtoValidator()
    {
        // Uçuş numarası: 1-4 rakam
        RuleFor(x => x.FlightNumber)
            .NotEmpty().WithMessage("Uçuş numarası zorunludur")
            .Matches(@"^\d{1,4}$").WithMessage("Uçuş numarası 1-4 rakam olmalıdır");

        // Havayolu ID
        RuleFor(x => x.AirlineId)
            .NotEmpty().WithMessage("Havayolu seçimi zorunludur");

        // Uçak tipi ID
        RuleFor(x => x.AircraftTypeId)
            .NotEmpty().WithMessage("Uçak tipi seçimi zorunludur");

        // Kalkış istasyonu ID
        RuleFor(x => x.OriginStationId)
            .NotEmpty().WithMessage("Kalkış istasyonu seçimi zorunludur");

        // Varış istasyonu ID
        RuleFor(x => x.DestinationStationId)
            .NotEmpty().WithMessage("Varış istasyonu seçimi zorunludur")
            .NotEqual(x => x.OriginStationId)
            .WithMessage("Kalkış ve varış istasyonu aynı olamaz");

        // Uçuş tarihi: >= Bugün
        RuleFor(x => x.FlightDate)
            .NotEmpty().WithMessage("Uçuş tarihi zorunludur")
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Uçuş tarihi bugünden önce olamaz");

        // STD
        RuleFor(x => x.ScheduledDepartureTime)
            .NotEmpty().WithMessage("Planlanan kalkış zamanı (STD) zorunludur");

        // STA
        RuleFor(x => x.ScheduledArrivalTime)
            .NotEmpty().WithMessage("Planlanan varış zamanı (STA) zorunludur");

        // Uçuş tipi ID
        RuleFor(x => x.FlightTypeId)
            .NotEmpty().WithMessage("Uçuş tipi seçimi zorunludur");

        // Açıklama (opsiyonel ama max 500 karakter)
        RuleFor(x => x.Remarks)
            .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir");
    }
}
