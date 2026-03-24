using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.Stations
{
    /// <summary>
    /// İstasyon oluşturma DTO'su
    /// </summary>
    public record CreateStationDto(
        string IcaoCode,
        string IataCode,
        string Name,
        string? City,
        string Country,
        string? CountryCode,
        string? Timezone,
        decimal? Latitude,
        decimal? Longitude
    );
}
