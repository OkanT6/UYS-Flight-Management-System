using FluentValidation;
using ReferenceManager.Application.DTOs.AircraftTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Validators.AircraftTypes
{
    /// <summary>
    /// Uçak tipi güncelleme DTO validator'ı
    /// </summary>
    public class UpdateAircraftTypeDtoValidator : AbstractValidator<UpdateAircraftTypeDto>
    {
        public UpdateAircraftTypeDtoValidator()
        {
            RuleFor(x => x.IcaoCode)
                .MaximumLength(4).WithMessage("ICAO kodu en fazla 4 karakter olabilir")
                .Matches("^[A-Z0-9]{2,4}$").WithMessage("ICAO kodu büyük harf ve rakamlardan oluşmalıdır")
                .When(x => !string.IsNullOrEmpty(x.IcaoCode));

            RuleFor(x => x.Model)
                .MaximumLength(50).WithMessage("Model en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Model));

            RuleFor(x => x.SeatCapacity)
                .GreaterThan(0).WithMessage("Koltuk kapasitesi 0'dan büyük olmalıdır")
                .LessThanOrEqualTo(1000).WithMessage("Koltuk kapasitesi 1000'den fazla olamaz")
                .When(x => x.SeatCapacity.HasValue);

            RuleFor(x => x.MaxRange)
                .GreaterThan(0).WithMessage("Menzil 0'dan büyük olmalıdır")
                .When(x => x.MaxRange.HasValue);

            RuleFor(x => x.CruiseSpeed)
                .GreaterThan(0).WithMessage("Cruise hızı 0'dan büyük olmalıdır")
                .When(x => x.CruiseSpeed.HasValue);

            RuleFor(x => x.Category)
                .MaximumLength(50).WithMessage("Kategori en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Category));
        }
    }

}
