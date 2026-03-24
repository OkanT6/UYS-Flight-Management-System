using System;

namespace ReferenceManager.Application.DTOs.Airlines
{
    /// <summary>
    /// Havayolu liste DTO'su (dropdown, listeler için)
    /// </summary>
    public class AirlineListDto
    {
        public Guid Id { get; set; }
        public string IataCode { get; set; } = string.Empty;
        public string IcaoCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
