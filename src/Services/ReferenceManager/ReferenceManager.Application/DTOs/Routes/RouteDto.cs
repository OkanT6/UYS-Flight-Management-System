using System;

namespace ReferenceManager.Application.DTOs.Routes
{
    /// <summary>
    /// Rota detay DTO'su
    /// </summary>
    public class RouteDto
    {
        public Guid Id { get; set; }
        public string RouteCode { get; set; } = string.Empty;
        public Guid OriginStationId { get; set; }
        public string OriginIcao { get; set; } = string.Empty;
        public string OriginIata { get; set; } = string.Empty;
        public string OriginName { get; set; } = string.Empty;
        public Guid DestinationStationId { get; set; }
        public string DestinationIcao { get; set; } = string.Empty;
        public string DestinationIata { get; set; } = string.Empty;
        public string DestinationName { get; set; } = string.Empty;
        public int? Distance { get; set; }
        public int? FlightDuration { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
