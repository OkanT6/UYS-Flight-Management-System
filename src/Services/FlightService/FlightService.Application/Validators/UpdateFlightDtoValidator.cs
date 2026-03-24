using FluentValidation;
using FlightService.Application.DTOs.Flights;

namespace FlightService.Application.Validators;

/// <summary>
/// UpdateFlightDto doğrulayıcısı
/// </summary>
public class UpdateFlightDtoValidator : AbstractValidator<UpdateFlightDto>
{
    public UpdateFlightDtoValidator()
    {
        // Açıklama (opsiyonel)
        RuleFor(x => x.Remarks)
            .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir");
    }
}

/// <summary>
/// UpdateFlightStatusDto doğrulayıcısı
/// </summary>
public class UpdateFlightStatusDtoValidator : AbstractValidator<UpdateFlightStatusDto>
{
    public UpdateFlightStatusDtoValidator()
    {
        // Durum enum kontrolü
        RuleFor(x => x.NewStatus)
            .IsInEnum().WithMessage("Geçersiz uçuş durumu");

        // Açıklama
        RuleFor(x => x.Remarks)
            .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir");
    }
}
