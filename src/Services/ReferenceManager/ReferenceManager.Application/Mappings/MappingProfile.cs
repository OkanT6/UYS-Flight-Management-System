using AutoMapper;
using ReferenceManager.Application.DTOs.AircraftTypes;
using ReferenceManager.Application.DTOs.Airlines;
using ReferenceManager.Application.DTOs.FlightTypes;
using ReferenceManager.Application.DTOs.Routes;
using ReferenceManager.Application.DTOs.Stations;
using ReferenceManager.Domain.Entities;
using ReferenceManager.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReferenceManager.Application.Mappings
{
    /// <summary>
    /// AutoMapper profili - Entity ↔ DTO dönüşümleri
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ========== AIRLINE MAPPINGS ==========

            // Entity → DTO
            CreateMap<Airline, AirlineDto>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Status == EntityStatus.Active));

            // Entity → ListDTO
            CreateMap<Airline, AirlineListDto>();

            // CreateDTO → Entity
            CreateMap<CreateAirlineDto, Airline>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => EntityStatus.Active))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.IcaoCode, opt => opt.MapFrom(src => src.IcaoCode.ToUpperInvariant()))
                .ForMember(dest => dest.IataCode, opt => opt.MapFrom(src => src.IataCode.ToUpperInvariant()));

            // ========== STATION MAPPINGS ==========

            // Entity → DTO
            CreateMap<Station, StationDto>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Status == EntityStatus.Active));

            // Entity → ListDTO
            CreateMap<Station, StationListDto>();

            // CreateDTO → Entity
            CreateMap<CreateStationDto, Station>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => EntityStatus.Active))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.OriginRoutes, opt => opt.Ignore())
                .ForMember(dest => dest.DestinationRoutes, opt => opt.Ignore())
                .ForMember(dest => dest.IcaoCode, opt => opt.MapFrom(src => src.IcaoCode.ToUpperInvariant()))
                .ForMember(dest => dest.IataCode, opt => opt.MapFrom(src => src.IataCode.ToUpperInvariant()))
                .ForMember(dest => dest.CountryCode, opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.CountryCode) ? null : src.CountryCode.ToUpperInvariant()));

            // ========== AIRCRAFT TYPE MAPPINGS ==========

            // Entity → DTO
            CreateMap<AircraftType, AircraftTypeDto>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Status == EntityStatus.Active));

            // Entity → ListDTO
            CreateMap<AircraftType, AircraftTypeListDto>();

            // CreateDTO → Entity
            CreateMap<CreateAircraftTypeDto, AircraftType>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => EntityStatus.Active))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.TypeCode, opt => opt.MapFrom(src => src.TypeCode.ToUpperInvariant()))
                .ForMember(dest => dest.IcaoCode, opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.IcaoCode) ? null : src.IcaoCode.ToUpperInvariant()));

            // ========== ROUTE MAPPINGS ==========

            // Entity → DTO (istasyon bilgileriyle)
            CreateMap<Route, RouteDto>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Status == EntityStatus.Active))
                .ForMember(dest => dest.OriginIcao, opt => opt.MapFrom(src => src.OriginStation.IcaoCode))
                .ForMember(dest => dest.OriginIata, opt => opt.MapFrom(src => src.OriginStation.IataCode))
                .ForMember(dest => dest.OriginName, opt => opt.MapFrom(src => src.OriginStation.Name))
                .ForMember(dest => dest.DestinationIcao, opt => opt.MapFrom(src => src.DestinationStation.IcaoCode))
                .ForMember(dest => dest.DestinationIata, opt => opt.MapFrom(src => src.DestinationStation.IataCode))
                .ForMember(dest => dest.DestinationName, opt => opt.MapFrom(src => src.DestinationStation.Name));

            // Entity → ListDTO
            CreateMap<Route, RouteListDto>()
                .ForMember(dest => dest.OriginIata, opt => opt.MapFrom(src => src.OriginStation.IataCode))
                .ForMember(dest => dest.DestinationIata, opt => opt.MapFrom(src => src.DestinationStation.IataCode));

            // CreateDTO → Entity
            CreateMap<CreateRouteDto, Route>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.RouteCode, opt => opt.Ignore()) // Service'de hesaplanacak
                .ForMember(dest => dest.Status, opt => opt.MapFrom(_ => EntityStatus.Active))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.OriginStation, opt => opt.Ignore())
                .ForMember(dest => dest.DestinationStation, opt => opt.Ignore());

            // ========== FLIGHT TYPE MAPPINGS ==========

            // Entity → DTO
            CreateMap<FlightType, FlightTypeDto>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.Status == EntityStatus.Active));

            // Entity → ListDTO
            CreateMap<FlightType, FlightTypeListDto>();
        }
    }
}
