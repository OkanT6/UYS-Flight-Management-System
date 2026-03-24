using AutoMapper;
using FlightArchive.Application.DTOs;
using FlightArchive.Domain.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FlightArchive.Application.Mappings;

/// <summary>
/// AutoMapper profili
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ArchivedFlightEvent -> ArchivedFlightEventDto
        CreateMap<ArchivedFlightEvent, ArchivedFlightEventDto>()
            .ForMember(dest => dest.EventType, opt => opt.MapFrom(src => src.EventType.ToString()))
            .ForMember(dest => dest.FlightDate, opt => opt.MapFrom(src => src.FlightDate.ToString("yyyy-MM-dd")))
            .ForMember(dest => dest.ScheduledDepartureTime, opt => opt.MapFrom(src => src.ScheduledDepartureTime.ToString("HH:mm")))
            .ForMember(dest => dest.ScheduledArrivalTime, opt => opt.MapFrom(src => src.ScheduledArrivalTime.ToString("HH:mm")))
            .ForMember(dest => dest.ActualDepartureTime, opt => opt.MapFrom(src => src.ActualDepartureTime.HasValue ? src.ActualDepartureTime.Value.ToString("o") : null))
            .ForMember(dest => dest.ActualArrivalTime, opt => opt.MapFrom(src => src.ActualArrivalTime.HasValue ? src.ActualArrivalTime.Value.ToString("o") : null));

        // ArchivedFlightEvent -> ArchivedFlightEventListDto
        CreateMap<ArchivedFlightEvent, ArchivedFlightEventListDto>()
            .ForMember(dest => dest.EventType, opt => opt.MapFrom(src => src.EventType.ToString()))
            .ForMember(dest => dest.FlightDate, opt => opt.MapFrom(src => src.FlightDate.ToString("yyyy-MM-dd")))
            .ForMember(dest => dest.Route, opt => opt.MapFrom(src => $"{src.OriginIcaoCode} → {src.DestinationIcaoCode}"));
    }
}
