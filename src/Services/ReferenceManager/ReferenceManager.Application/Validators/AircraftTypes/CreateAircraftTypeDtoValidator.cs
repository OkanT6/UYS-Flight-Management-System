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
    /// Uçak tipi oluşturma DTO validator'ı
    /// </summary>
    public class CreateAircraftTypeDtoValidator : AbstractValidator<CreateAircraftTypeDto>
    {
        public CreateAircraftTypeDtoValidator()
        {
            RuleFor(x => x.TypeCode)
                .NotEmpty().WithMessage("Tip kodu zorunludur")
                .MinimumLength(2).WithMessage("Tip kodu en az 2 karakter olmalıdır")
                .MaximumLength(4).WithMessage("Tip kodu en fazla 4 karakter olabilir")
                .Matches("^[A-Z0-9]{2,4}$").WithMessage("Tip kodu büyük harf ve rakamlardan oluşmalıdır (örn: A320)");

            RuleFor(x => x.IcaoCode)
                .MaximumLength(4).WithMessage("ICAO kodu en fazla 4 karakter olabilir")
                .Matches("^[A-Z0-9]{2,4}$").WithMessage("ICAO kodu büyük harf ve rakamlardan oluşmalıdır")
                .When(x => !string.IsNullOrEmpty(x.IcaoCode));

            RuleFor(x => x.Manufacturer)
                .NotEmpty().WithMessage("Üretici zorunludur")
                .MaximumLength(50).WithMessage("Üretici en fazla 50 karakter olabilir");

            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Model zorunludur")
                .MaximumLength(50).WithMessage("Model en fazla 50 karakter olabilir");

            RuleFor(x => x.SeatCapacity)
                .GreaterThan(0).WithMessage("Koltuk kapasitesi 0'dan büyük olmalıdır")
                .LessThanOrEqualTo(1000).WithMessage("Koltuk kapasitesi 1000'den fazla olamaz")
                .When(x => x.SeatCapacity.HasValue);

            RuleFor(x => x.MaxRange)
                .GreaterThan(0).WithMessage("Menzil 0'dan büyük olmalıdır")
                .LessThanOrEqualTo(20000).WithMessage("Menzil 20000 km'den fazla olamaz")
                .When(x => x.MaxRange.HasValue);

            RuleFor(x => x.CruiseSpeed)
                .GreaterThan(0).WithMessage("Cruise hızı 0'dan büyük olmalıdır")
                .LessThanOrEqualTo(1500).WithMessage("Cruise hızı 1500 km/h'den fazla olamaz")
                .When(x => x.CruiseSpeed.HasValue);

            RuleFor(x => x.Category)
                .MaximumLength(50).WithMessage("Kategori en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Category));
        }
    }
}
