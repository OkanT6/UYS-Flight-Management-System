using System;

namespace ReferenceManager.Application.DTOs.Routes
{
    /// <summary>
    /// Rota liste DTO'su
    /// </summary>
    public class RouteListDto
    {
        public Guid Id { get; set; }
        public string RouteCode { get; set; } = string.Empty;
        public string OriginIata { get; set; } = string.Empty;
        public string DestinationIata { get; set; } = string.Empty;
        public int? FlightDuration { get; set; }
    }
}
