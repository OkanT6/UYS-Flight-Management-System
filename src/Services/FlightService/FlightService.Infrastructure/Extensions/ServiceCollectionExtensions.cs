using FlightService.Application.Interfaces.Caching;
using FlightService.Application.Interfaces.Services;
using FlightService.Application.Services;
using FlightService.Domain.Interfaces;
using FlightService.Infrastructure.Caching;
using FlightService.Infrastructure.Data;
using FlightService.Infrastructure.Kafka;
using FlightService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace FlightService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // MySQL DbContext
        var connectionString = configuration.GetConnectionString("FlightDb");
        services.AddDbContext<FlightDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
                mySqlOptions => mySqlOptions.EnableRetryOnFailure(3, TimeSpan.FromSeconds(5), null)));

        // Redis (DB0 - Reference Cache - READ-ONLY)
        var redisConnectionString = configuration.GetConnectionString("Redis") ?? "localhost:6379,defaultDatabase=0,abortConnect=false";
        services.AddSingleton<IConnectionMultiplexer>(sp => ConnectionMultiplexer.Connect(redisConnectionString));

        // Repositories
        services.AddScoped<IFlightRepository, FlightRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<IReferenceCacheService, ReferenceCacheService>();
        services.AddScoped<IFlightService, FlightServiceImpl>();

        // Kafka Producer
        services.AddSingleton<IFlightEventPublisher, FlightEventPublisher>();

        return services;
    }
}
