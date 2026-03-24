using Microsoft.EntityFrameworkCore;
using ReferenceManager.Domain.Entities;
using ReferenceManager.Domain.Enums;

namespace ReferenceManager.Infrastructure.Data.Seeds;

/// <summary>
/// Varsayılan referans verilerini seed eder
/// </summary>
public static class ReferenceDataSeed
{
    public static void SeedData(ModelBuilder modelBuilder)
    {
        SeedFlightTypes(modelBuilder);
        SeedAirlines(modelBuilder);
        SeedStations(modelBuilder);
        SeedAircraftTypes(modelBuilder);
    }

    private static void SeedFlightTypes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FlightType>().HasData(
            new FlightType
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Code = "PAX",
                Name = "Passenger",
                Description = "Yolcu taşıma uçuşu",
                SortOrder = 1,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new FlightType
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Code = "CGO",
                Name = "Cargo",
                Description = "Kargo taşıma uçuşu",
                SortOrder = 2,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new FlightType
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Code = "POS",
                Name = "Positioning",
                Description = "Ferry/Teknik konumlandırma uçuşu",
                SortOrder = 3,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }

    private static void SeedAirlines(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Airline>().HasData(
            new Airline
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IcaoCode = "THY",
                IataCode = "TK",
                Name = "Türk Hava Yolları",
                Country = "Türkiye",
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Airline
            {
                Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                IcaoCode = "PGT",
                IataCode = "PC",
                Name = "Pegasus Airlines",
                Country = "Türkiye",
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Airline
            {
                Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                IcaoCode = "SXS",
                IataCode = "XQ",
                Name = "SunExpress",
                Country = "Türkiye",
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Airline
            {
                Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                IcaoCode = "AJA",
                IataCode = "AJ",
                Name = "AnadoluJet",
                Country = "Türkiye",
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }

    private static void SeedStations(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Station>().HasData(
            new Station
            {
                Id = Guid.Parse("11111111-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IcaoCode = "LTFM",
                IataCode = "IST",
                Name = "İstanbul Havalimanı",
                City = "İstanbul",
                Country = "Türkiye",
                CountryCode = "TR",
                Timezone = "Europe/Istanbul",
                Latitude = 41.2753m,
                Longitude = 28.7519m,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Station
            {
                Id = Guid.Parse("22222222-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IcaoCode = "LTFJ",
                IataCode = "SAW",
                Name = "Sabiha Gökçen Havalimanı",
                City = "İstanbul",
                Country = "Türkiye",
                CountryCode = "TR",
                Timezone = "Europe/Istanbul",
                Latitude = 40.8986m,
                Longitude = 29.3092m,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Station
            {
                Id = Guid.Parse("33333333-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IcaoCode = "LTAC",
                IataCode = "ESB",
                Name = "Ankara Esenboğa Havalimanı",
                City = "Ankara",
                Country = "Türkiye",
                CountryCode = "TR",
                Timezone = "Europe/Istanbul",
                Latitude = 40.1281m,
                Longitude = 32.9951m,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Station
            {
                Id = Guid.Parse("44444444-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IcaoCode = "LTBJ",
                IataCode = "ADB",
                Name = "İzmir Adnan Menderes Havalimanı",
                City = "İzmir",
                Country = "Türkiye",
                CountryCode = "TR",
                Timezone = "Europe/Istanbul",
                Latitude = 38.2924m,
                Longitude = 27.1570m,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Station
            {
                Id = Guid.Parse("55555555-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IcaoCode = "LTAI",
                IataCode = "AYT",
                Name = "Antalya Havalimanı",
                City = "Antalya",
                Country = "Türkiye",
                CountryCode = "TR",
                Timezone = "Europe/Istanbul",
                Latitude = 36.8987m,
                Longitude = 30.8005m,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Station
            {
                Id = Guid.Parse("66666666-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IcaoCode = "LTBS",
                IataCode = "DLM",
                Name = "Dalaman Havalimanı",
                City = "Muğla",
                Country = "Türkiye",
                CountryCode = "TR",
                Timezone = "Europe/Istanbul",
                Latitude = 36.7131m,
                Longitude = 28.7925m,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Station
            {
                Id = Guid.Parse("77777777-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IcaoCode = "LTFE",
                IataCode = "BJV",
                Name = "Bodrum Milas Havalimanı",
                City = "Muğla",
                Country = "Türkiye",
                CountryCode = "TR",
                Timezone = "Europe/Istanbul",
                Latitude = 37.2506m,
                Longitude = 27.6643m,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new Station
            {
                Id = Guid.Parse("88888888-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                IcaoCode = "LTCG",
                IataCode = "TZX",
                Name = "Trabzon Havalimanı",
                City = "Trabzon",
                Country = "Türkiye",
                CountryCode = "TR",
                Timezone = "Europe/Istanbul",
                Latitude = 40.9950m,
                Longitude = 39.7897m,
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }

    private static void SeedAircraftTypes(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AircraftType>().HasData(
            new AircraftType
            {
                Id = Guid.Parse("11111111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                TypeCode = "A320",
                IcaoCode = "A320",
                Manufacturer = "Airbus",
                Model = "A320-200",
                SeatCapacity = 180,
                MaxRange = 6100,
                CruiseSpeed = 840,
                Category = "Narrow-body",
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AircraftType
            {
                Id = Guid.Parse("22222222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                TypeCode = "A321",
                IcaoCode = "A321",
                Manufacturer = "Airbus",
                Model = "A321-200",
                SeatCapacity = 220,
                MaxRange = 5950,
                CruiseSpeed = 840,
                Category = "Narrow-body",
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AircraftType
            {
                Id = Guid.Parse("33333333-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                TypeCode = "A20N",
                IcaoCode = "A20N",
                Manufacturer = "Airbus",
                Model = "A320neo",
                SeatCapacity = 180,
                MaxRange = 6500,
                CruiseSpeed = 840,
                Category = "Narrow-body",
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AircraftType
            {
                Id = Guid.Parse("44444444-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                TypeCode = "B738",
                IcaoCode = "B738",
                Manufacturer = "Boeing",
                Model = "737-800",
                SeatCapacity = 189,
                MaxRange = 5765,
                CruiseSpeed = 850,
                Category = "Narrow-body",
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AircraftType
            {
                Id = Guid.Parse("55555555-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                TypeCode = "B77W",
                IcaoCode = "B77W",
                Manufacturer = "Boeing",
                Model = "777-300ER",
                SeatCapacity = 396,
                MaxRange = 13650,
                CruiseSpeed = 905,
                Category = "Wide-body",
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new AircraftType
            {
                Id = Guid.Parse("66666666-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                TypeCode = "B789",
                IcaoCode = "B789",
                Manufacturer = "Boeing",
                Model = "787-9 Dreamliner",
                SeatCapacity = 296,
                MaxRange = 14140,
                CruiseSpeed = 903,
                Category = "Wide-body",
                Status = EntityStatus.Active,
                CreatedAt = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
