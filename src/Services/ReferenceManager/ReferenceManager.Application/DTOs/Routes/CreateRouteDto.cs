using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.DTOs.Routes
{
    /// <summary>
    /// Rota oluşturma DTO'su
    /// </summary>
    public record CreateRouteDto(
        Guid OriginStationId,
        Guid DestinationStationId,
        int? Distance,
        int? FlightDuration
    );
}
