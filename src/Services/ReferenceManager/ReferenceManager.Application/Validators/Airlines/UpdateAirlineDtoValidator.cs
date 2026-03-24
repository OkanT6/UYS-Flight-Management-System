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
    /// Havayolu güncelleme DTO validator'ı
    /// </summary>
    public class UpdateAirlineDtoValidator : AbstractValidator<UpdateAirlineDto>
    {
        public UpdateAirlineDtoValidator()
        {
            RuleFor(x => x.Name)
                .MinimumLength(2).WithMessage("Havayolu adı en az 2 karakter olmalıdır")
                .MaximumLength(100).WithMessage("Havayolu adı en fazla 100 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Name));

            RuleFor(x => x.Country)
                .MaximumLength(50).WithMessage("Ülke adı en fazla 50 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.Country));

            RuleFor(x => x.LogoUrl)
                .MaximumLength(500).WithMessage("Logo URL en fazla 500 karakter olabilir")
                .When(x => !string.IsNullOrEmpty(x.LogoUrl));
        }
    }
}
