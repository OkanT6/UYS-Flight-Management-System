using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.Airlines
{
    /// <summary>
    /// Havayolu güncelleme DTO'su (tüm alanlar opsiyonel)
    /// </summary>
    public record UpdateAirlineDto(
        string? Name,
        string? Country,
        string? LogoUrl,
        bool? IsActive
    );
}
