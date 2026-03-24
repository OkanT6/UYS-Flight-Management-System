using System;

namespace ReferenceManager.Application.DTOs.FlightTypes
{
    /// <summary>
    /// Uçuş tipi liste DTO'su
    /// </summary>
    public class FlightTypeListDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
