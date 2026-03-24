using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.Stations
{
    /// <summary>
    /// İstasyon güncelleme DTO'su (tüm alanlar opsiyonel)
    /// </summary>
    public record UpdateStationDto(
        string? Name,
        string? City,
        string? Country,
        string? CountryCode,
        string? Timezone,
        decimal? Latitude,
        decimal? Longitude,
        bool? IsActive
    );
}
