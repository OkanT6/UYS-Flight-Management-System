using FluentValidation;
using ReferenceManager.Application.DTOs.Routes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Validators.Routes
{
    /// <summary>
    /// Rota oluşturma DTO validator'ı
    /// </summary>
    public class CreateRouteDtoValidator : AbstractValidator<CreateRouteDto>
    {
        public CreateRouteDtoValidator()
        {
            RuleFor(x => x.OriginStationId)
                .NotEmpty().WithMessage("Kalkış istasyonu zorunludur");

            RuleFor(x => x.DestinationStationId)
                .NotEmpty().WithMessage("Varış istasyonu zorunludur")
                .NotEqual(x => x.OriginStationId).WithMessage("Kalkış ve varış istasyonu aynı olamaz");

            RuleFor(x => x.Distance)
                .GreaterThan(0).WithMessage("Mesafe 0'dan büyük olmalıdır")
                .LessThanOrEqualTo(20000).WithMessage("Mesafe 20000 km'den fazla olamaz")
                .When(x => x.Distance.HasValue);

            RuleFor(x => x.FlightDuration)
                .GreaterThan(0).WithMessage("Uçuş süresi 0'dan büyük olmalıdır")
                .LessThanOrEqualTo(1440).WithMessage("Uçuş süresi 24 saatten (1440 dakika) fazla olamaz")
                .When(x => x.FlightDuration.HasValue);
        }
    }
}
