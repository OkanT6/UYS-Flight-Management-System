using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ReferenceManager.Application.Interfaces.Caching;
using ReferenceManager.Application.Interfaces.Services;
using ReferenceManager.Application.Services;
using ReferenceManager.Domain.Interfaces;
using ReferenceManager.Infrastructure.Caching;
using ReferenceManager.Infrastructure.Data;
using ReferenceManager.Infrastructure.Repositories;
using StackExchange.Redis;

namespace ReferenceManager.Infrastructure.Extensions
{
    /// <summary>
    /// Infrastructure layer DI extension'ları
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Infrastructure servislerini DI container'a ekler
        /// </summary>
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // DbContext
            services.AddDbContext<ReferenceDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("ReferenceDb");
                options.UseMySql(
                    connectionString,
                    ServerVersion.AutoDetect(connectionString),
                    mySqlOptions =>
                    {
                        mySqlOptions.MigrationsAssembly(typeof(ReferenceDbContext).Assembly.FullName);
                        mySqlOptions.EnableRetryOnFailure(3);
                    });
            });

            // Redis
            var redisConnectionString = configuration.GetConnectionString("Redis") ?? "localhost:6379,defaultDatabase=0";
            services.AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var configOptions = ConfigurationOptions.Parse(redisConnectionString);
                configOptions.AbortOnConnectFail = false;
                return ConnectionMultiplexer.Connect(configOptions);
            });

            // Cache Settings
            services.Configure<CacheSettings>(options =>
            {
                options.ConnectionString = redisConnectionString;
                options.DefaultExpirationHours = configuration.GetValue<int>("Cache:DefaultExpirationHours", 24);
                options.ListExpirationHours = configuration.GetValue<int>("Cache:ListExpirationHours", 1);
            });

            // Repositories
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IAirlineRepository, AirlineRepository>();
            services.AddScoped<IStationRepository, StationRepository>();
            services.AddScoped<IAircraftTypeRepository, AircraftTypeRepository>();
            services.AddScoped<IRouteRepository, RouteRepository>();
            services.AddScoped<IFlightTypeRepository, FlightTypeRepository>();

            // Cache Service
            services.AddScoped<ICacheService, RedisCacheService>();

            // Application Services
            services.AddScoped<IAirlineService, AirlineService>();
            services.AddScoped<IStationService, StationService>();
            services.AddScoped<IAircraftTypeService, AircraftTypeService>();
            services.AddScoped<IRouteService, RouteService>();
            services.AddScoped<IFlightTypeService, FlightTypeService>();

            return services;
        }
    }
}
