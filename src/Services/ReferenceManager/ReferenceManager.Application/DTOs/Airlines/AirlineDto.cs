using System;

namespace ReferenceManager.Application.DTOs.Airlines
{
    /// <summary>
    /// Havayolu detay DTO'su (tam bilgi)
    /// </summary>
    public class AirlineDto
    {
        public Guid Id { get; set; }
        public string IcaoCode { get; set; } = string.Empty;
        public string IataCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Country { get; set; }
        public string? LogoUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
