using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.AircraftTypes
{
    /// <summary>
    /// Uçak tipi güncelleme DTO'su (tüm alanlar opsiyonel)
    /// </summary>
    public record UpdateAircraftTypeDto(
        string? IcaoCode,
        string? Model,
        int? SeatCapacity,
        int? MaxRange,
        int? CruiseSpeed,
        string? Category,
        bool? IsActive
    );
}
