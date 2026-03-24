using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.Airlines
{
    /// <summary>
    /// Havayolu oluşturma DTO'su
    /// </summary>
    public record CreateAirlineDto(
        string IcaoCode,
        string IataCode,
        string Name,
        string? Country,
        string? LogoUrl
    );
}
