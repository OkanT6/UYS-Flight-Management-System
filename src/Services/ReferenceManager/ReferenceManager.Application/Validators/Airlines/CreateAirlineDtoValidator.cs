using FluentValidation;
using ReferenceManager.Application.DTOs.Airlines;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Validators.Airlines
{
    /// <summary>
    /// Havayolu oluşturma DTO validator'ı
    /// </summary>
    public class CreateAirlineDtoValidator : AbstractValidator<CreateAirlineDto>
    {
        public CreateAirlineDtoValidator()
        {
            RuleFor(x => x.IcaoCode)
                .NotEmpty().WithMessage("ICAO kodu zorunludur")
                .Length(3).WithMessage("ICAO kodu 3 karakter olmalıdır")
                .Matches("^[A-Z]{3}$").WithMessage("ICAO kodu sadece büyük harf içermelidir (örn: THY)");

            RuleFor(x => x.IataCode)
                .NotEmpty().WithMessage("IATA kodu zorunludur")
                .Length(2).WithMessage("IATA kodu 2 karakter olmalıdır")
                .Matches("^[A-Z0-9]{2}$").WithMessage("IATA kodu büyük harf veya rakam içermelidir (örn: TK)");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Havayolu adı zorunludur")
                .MinimumLength(2).WithMessage("Havayolu adı en az 2 karakter olmalıdır")
                .MaximumLength(100).WithMessage("Havayolu adı en fazla 100 karakter olabilir");

            RuleFor(x => x.Country)
                .MaximumLength(50).WithMessage("Ülke adı en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Country));

            RuleFor(x => x.LogoUrl)
                .MaximumLength(500).WithMessage("Logo URL en fazla 500 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.LogoUrl));
        }
    }
}
