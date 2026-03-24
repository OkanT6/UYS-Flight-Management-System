using System;

namespace ReferenceManager.Application.DTOs.AircraftTypes
{
    /// <summary>
    /// Uçak tipi detay DTO'su
    /// </summary>
    public class AircraftTypeDto
    {
        public Guid Id { get; set; }
        public string TypeCode { get; set; } = string.Empty;
        public string? IcaoCode { get; set; }
        public string? Manufacturer { get; set; }
        public string? Model { get; set; }
        public string? Category { get; set; }
        public int? SeatCapacity { get; set; }
        public int? MaxRange { get; set; }
        public int? CruiseSpeed { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
