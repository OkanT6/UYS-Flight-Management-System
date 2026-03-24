using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.Routes
{
    /// <summary>
    /// Rota güncelleme DTO'su (tüm alanlar opsiyonel)
    /// </summary>
    public record UpdateRouteDto(
        int? Distance,
        int? FlightDuration,
        bool? IsActive
    );
}
