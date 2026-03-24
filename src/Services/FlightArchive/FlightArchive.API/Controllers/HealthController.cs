using FlightArchive.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlightArchive.API.Controllers;

/// <summary>
/// Health check controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ArchiveDbContext _dbContext;

    public HealthController(ArchiveDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// Servis durumu
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var dbHealthy = false;
        var eventCount = 0;

        try
        {
            eventCount = await _dbContext.ArchivedFlightEvents.CountAsync();
            dbHealthy = true;
        }
        catch
        {
            dbHealthy = false;
        }

        return Ok(new
        {
            status = dbHealthy ? "healthy" : "degraded",
            service = "FlightArchive",
            timestamp = DateTime.UtcNow,
            database = new
            {
                connected = dbHealthy,
                provider = "PostgreSQL",
                eventCount
            }
        });
    }
}
