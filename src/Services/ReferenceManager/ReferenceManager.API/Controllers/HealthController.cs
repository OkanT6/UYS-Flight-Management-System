using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReferenceManager.Infrastructure.Data;
using StackExchange.Redis;

namespace ReferenceManager.API.Controllers;

/// <summary>
/// Health check endpoint'leri
/// </summary>
[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    private readonly ReferenceDbContext _dbContext;
    private readonly IConnectionMultiplexer _redis;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        ReferenceDbContext dbContext,
        IConnectionMultiplexer redis,
        ILogger<HealthController> logger)
    {
        _dbContext = dbContext;
        _redis = redis;
        _logger = logger;
    }

    /// <summary>
    /// Basit health check
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "Healthy",
            service = "ReferenceManager",
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
    }

    /// <summary>
    /// Detaylı health check (DB + Redis)
    /// </summary>
    [HttpGet("ready")]
    public async Task<IActionResult> Ready()
    {
        var checks = new Dictionary<string, object>();
        var allHealthy = true;

        // Database check
        try
        {
            await _dbContext.Database.ExecuteSqlRawAsync("SELECT 1");
            checks["database"] = new { status = "Healthy", database = "reference_db" };
        }
        catch (Exception ex)
        {
            checks["database"] = new { status = "Unhealthy", error = ex.Message };
            allHealthy = false;
            _logger.LogError(ex, "Database health check failed");
        }

        // Redis check
        try
        {
            var db = _redis.GetDatabase();
            var pong = await db.PingAsync();
            checks["redis"] = new { status = "Healthy", latency = $"{pong.TotalMilliseconds}ms" };
        }
        catch (Exception ex)
        {
            checks["redis"] = new { status = "Unhealthy", error = ex.Message };
            allHealthy = false;
            _logger.LogError(ex, "Redis health check failed");
        }

        var health = new
        {
            status = allHealthy ? "Healthy" : "Unhealthy",
            service = "ReferenceManager",
            timestamp = DateTime.UtcNow,
            checks
        };

        return allHealthy ? Ok(health) : StatusCode(503, health);
    }

    /// <summary>
    /// Liveness check (Kubernetes için)
    /// </summary>
    [HttpGet("live")]
    public IActionResult Live()
    {
        return Ok(new { status = "Alive", timestamp = DateTime.UtcNow });
    }
}
