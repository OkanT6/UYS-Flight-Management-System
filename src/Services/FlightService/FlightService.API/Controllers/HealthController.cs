using Microsoft.AspNetCore.Mvc;
using FlightService.Infrastructure.Data;
using StackExchange.Redis;

namespace FlightService.API.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    private readonly FlightDbContext _dbContext;
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<HealthController> _logger;

    public HealthController(FlightDbContext dbContext, IConnectionMultiplexer redis, ILogger<HealthController> logger)
    {
        _dbContext = dbContext;
        _redis = redis;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { status = "healthy", service = "FlightService", timestamp = DateTime.UtcNow });
    }

    [HttpGet("details")]
    public async Task<IActionResult> GetDetails()
    {
        var dbHealthy = await CheckDatabaseAsync();
        var redisHealthy = await CheckRedisAsync();

        var health = new
        {
            status = dbHealthy && redisHealthy ? "healthy" : "unhealthy",
            service = "FlightService",
            timestamp = DateTime.UtcNow,
            checks = new
            {
                database = new { healthy = dbHealthy, message = dbHealthy ? "Connected" : "Failed" },
                redis = new { healthy = redisHealthy, message = redisHealthy ? "Connected (DB0)" : "Failed" }
            }
        };

        return dbHealthy && redisHealthy ? Ok(health) : StatusCode(503, health);
    }

    private async Task<bool> CheckDatabaseAsync()
    {
        try
        {
            return await _dbContext.Database.CanConnectAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database health check failed");
            return false;
        }
    }

    private async Task<bool> CheckRedisAsync()
    {
        try
        {
            var db = _redis.GetDatabase(0);
            await db.PingAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Redis health check failed");
            return false;
        }
    }
}
