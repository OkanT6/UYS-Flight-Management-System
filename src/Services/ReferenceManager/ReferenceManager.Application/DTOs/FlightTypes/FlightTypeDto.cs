using System;

namespace ReferenceManager.Application.DTOs.FlightTypes
{
    /// <summary>
    /// Uçuş tipi detay DTO'su
    /// </summary>
    public class FlightTypeDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
