using FlightArchive.Application.Interfaces;
using FlightArchive.Application.Mappings;
using FlightArchive.Application.Services;
using FlightArchive.Domain.Interfaces;
using FlightArchive.Infrastructure.Data;
using FlightArchive.Infrastructure.Kafka;
using FlightArchive.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FlightArchive.Infrastructure.Extensions;

/// <summary>
/// Dependency Injection extensions
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFlightArchiveInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // PostgreSQL DbContext
        services.AddDbContext<ArchiveDbContext>(options =>
        {
            options.UseNpgsql(
                configuration.GetConnectionString("ArchiveDb"),
                npgsqlOptions =>
                {
                    npgsqlOptions.MigrationsAssembly(typeof(ArchiveDbContext).Assembly.FullName);
                    npgsqlOptions.EnableRetryOnFailure(3);
                });
        });

        // Repositories
        services.AddScoped<IArchiveRepository, ArchiveRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<IArchiveService, ArchiveService>();

        // AutoMapper
        services.AddAutoMapper(typeof(MappingProfile).Assembly);

        // Kafka Consumer (BackgroundService)
        services.AddHostedService<FlightEventConsumer>();

        return services;
    }
}
