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
    /// İstasyon güncelleme DTO validator'ı
    /// </summary>
    public class UpdateStationDtoValidator : AbstractValidator<UpdateStationDto>
    {
        public UpdateStationDtoValidator()
        {
            RuleFor(x => x.Name)
                .MinimumLength(2).WithMessage("İstasyon adı en az 2 karakter olmalıdır")
                .MaximumLength(100).WithMessage("İstasyon adı en fazla 100 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Name));

            RuleFor(x => x.Country)
                .MaximumLength(50).WithMessage("Ülke adı en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Country));

            RuleFor(x => x.City)
                .MaximumLength(50).WithMessage("Şehir adı en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.City));

            RuleFor(x => x.CountryCode)
                .Length(2).WithMessage("Ülke kodu 2 karakter olmalıdır")
                .Matches("^[A-Z]{2}$").WithMessage("Ülke kodu büyük harf olmalıdır")
                .When(x => !string.IsNullOrEmpty(x.CountryCode));

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90).WithMessage("Enlem -90 ile 90 arasında olmalıdır")
                .When(x => x.Latitude.HasValue);

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180).WithMessage("Boylam -180 ile 180 arasında olmalıdır")
                .When(x => x.Longitude.HasValue);
        }
    }
}
