using System;

namespace ReferenceManager.Application.DTOs.Stations
{
    /// <summary>
    /// İstasyon detay DTO'su (tam bilgi)
    /// </summary>
    public class StationDto
    {
        public Guid Id { get; set; }
        public string IcaoCode { get; set; } = string.Empty;
        public string IataCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? City { get; set; }
        public string Country { get; set; } = string.Empty;
        public string? CountryCode { get; set; }
        public string? Timezone { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
