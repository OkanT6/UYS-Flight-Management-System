using System;

namespace ReferenceManager.Application.DTOs.Stations
{
    /// <summary>
    /// İstasyon liste DTO'su (dropdown, listeler için)
    /// </summary>
    public class StationListDto
    {
        public Guid Id { get; set; }
        public string IataCode { get; set; } = string.Empty;
        public string IcaoCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? City { get; set; }
        public string Country { get; set; } = string.Empty;
    }
}
