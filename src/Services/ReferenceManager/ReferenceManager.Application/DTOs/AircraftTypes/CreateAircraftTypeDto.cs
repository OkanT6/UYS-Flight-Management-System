using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.AircraftTypes
{
    /// <summary>
    /// Uçak tipi oluşturma DTO'su
    /// </summary>
    public record CreateAircraftTypeDto(
        string TypeCode,
        string? IcaoCode,
        string Manufacturer,
        string Model,
        int? SeatCapacity,
        int? MaxRange,
        int? CruiseSpeed,
        string? Category
    );
}
