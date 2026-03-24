using System;

namespace ReferenceManager.Application.DTOs.AircraftTypes
{
    /// <summary>
    /// Uçak tipi liste DTO'su
    /// </summary>
    public class AircraftTypeListDto
    {
        public Guid Id { get; set; }
        public string TypeCode { get; set; } = string.Empty;
        public string? IcaoCode { get; set; }
        public string? Manufacturer { get; set; }
        public string? Model { get; set; }
    }
}
