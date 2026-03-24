using AutoMapper;
using FlightService.Application.DTOs.Flights;
using FlightService.Domain.Entities;
using FlightService.Domain.Enums;

namespace FlightService.Application.Mappings;

/// <summary>
/// AutoMapper profili
/// Entity ↔ DTO dönüşümlerini tanımlar
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Flight → FlightDto (Detay görünümü)
        CreateMap<Flight, FlightDto>()
            .ForMember(dest => dest.FullFlightCode, opt => opt.MapFrom(src => src.FullFlightCode))
            .ForMember(dest => dest.ScheduledDepartureDateTime, opt => opt.MapFrom(src => src.ScheduledDepartureDateTime))
            .ForMember(dest => dest.ScheduledArrivalDateTime, opt => opt.MapFrom(src => src.ScheduledArrivalDateTime))
            .ForMember(dest => dest.FlightStatusName, opt => opt.MapFrom(src => src.FlightStatus.ToString()))
            .ForMember(dest => dest.DelayMinutes, opt => opt.MapFrom(src => src.DelayMinutes))
            .ForMember(dest => dest.PlannedDurationMinutes, opt => opt.MapFrom(src => src.PlannedDurationMinutes))
            // Redis'ten enrich edilecek alanlar - sonra doldurulur
            .ForMember(dest => dest.AirlineName, opt => opt.Ignore())
            .ForMember(dest => dest.AircraftModel, opt => opt.Ignore())
            .ForMember(dest => dest.OriginIataCode, opt => opt.Ignore())
            .ForMember(dest => dest.OriginName, opt => opt.Ignore())
            .ForMember(dest => dest.DestinationIataCode, opt => opt.Ignore())
            .ForMember(dest => dest.DestinationName, opt => opt.Ignore())
            .ForMember(dest => dest.FlightTypeName, opt => opt.Ignore());

        // Flight → FlightListDto (Liste görünümü)
        CreateMap<Flight, FlightListDto>()
            .ForMember(dest => dest.FullFlightCode, opt => opt.MapFrom(src => src.FullFlightCode))
            .ForMember(dest => dest.FlightStatusName, opt => opt.MapFrom(src => src.FlightStatus.ToString()))
            .ForMember(dest => dest.DelayMinutes, opt => opt.MapFrom(src => src.DelayMinutes));

        // CreateFlightDto → Flight
        CreateMap<CreateFlightDto, Flight>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Status, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
            .ForMember(dest => dest.FlightStatus, opt => opt.MapFrom(_ => FlightStatus.Scheduled))
            .ForMember(dest => dest.Version, opt => opt.MapFrom(_ => 1))
            // Denormalize alanlar - service'te doldurulur
            .ForMember(dest => dest.AirlineIataCode, opt => opt.Ignore())
            .ForMember(dest => dest.AircraftTypeCode, opt => opt.Ignore())
            .ForMember(dest => dest.OriginIcaoCode, opt => opt.Ignore())
            .ForMember(dest => dest.DestinationIcaoCode, opt => opt.Ignore())
            .ForMember(dest => dest.FlightTypeCode, opt => opt.Ignore())
            // Zamanlar
            .ForMember(dest => dest.ActualDepartureTime, opt => opt.Ignore())
            .ForMember(dest => dest.ActualArrivalTime, opt => opt.Ignore())
            .ForMember(dest => dest.EstimatedDepartureTime, opt => opt.Ignore())
            .ForMember(dest => dest.EstimatedArrivalTime, opt => opt.Ignore());
    }
}
