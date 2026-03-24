using FluentValidation;
using ReferenceManager.Application.DTOs.Stations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Validators.Stations
{
    /// <summary>
    /// İstasyon oluşturma DTO validator'ı
    /// </summary>
    public class CreateStationDtoValidator : AbstractValidator<CreateStationDto>
    {
        public CreateStationDtoValidator()
        {
            RuleFor(x => x.IcaoCode)
                .NotEmpty().WithMessage("ICAO kodu zorunludur")
                .Length(4).WithMessage("ICAO kodu 4 karakter olmalıdır")
                .Matches("^[A-Z]{4}$").WithMessage("ICAO kodu sadece büyük harf içermelidir (örn: LTFM)");

            RuleFor(x => x.IataCode)
                .NotEmpty().WithMessage("IATA kodu zorunludur")
                .Length(3).WithMessage("IATA kodu 3 karakter olmalıdır")
                .Matches("^[A-Z]{3}$").WithMessage("IATA kodu sadece büyük harf içermelidir (örn: IST)");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("İstasyon adı zorunludur")
                .MinimumLength(2).WithMessage("İstasyon adı en az 2 karakter olmalıdır")
                .MaximumLength(100).WithMessage("İstasyon adı en fazla 100 karakter olabilir");

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Ülke zorunludur")
                .MaximumLength(50).WithMessage("Ülke adı en fazla 50 karakter olabilir");

            RuleFor(x => x.City)
                .MaximumLength(50).WithMessage("Şehir adı en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.City));

            RuleFor(x => x.CountryCode)
                .Length(2).WithMessage("Ülke kodu 2 karakter olmalıdır (ISO 3166-1 alpha-2)")
                .Matches("^[A-Z]{2}$").WithMessage("Ülke kodu büyük harf olmalıdır (örn: TR)")
                .When(x => !string.IsNullOrEmpty(x.CountryCode));

            RuleFor(x => x.Timezone)
                .MaximumLength(50).WithMessage("Zaman dilimi en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Timezone));

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90).WithMessage("Enlem -90 ile 90 arasında olmalıdır")
                .When(x => x.Latitude.HasValue);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180).WithMessage("Boylam -180 ile 180 arasında olmalıdır")
                .When(x => x.Longitude.HasValue);
        }
    }
}
