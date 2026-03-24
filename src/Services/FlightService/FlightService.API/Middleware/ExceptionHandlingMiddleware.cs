using System.Text.Json;
using FlightService.Application.DTOs.Common;
using FlightService.Application.Exceptions;

namespace FlightService.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            NotFoundException ex => (StatusCodes.Status404NotFound, ApiResponse.Fail(ex.Message)),
            DuplicateException ex => (StatusCodes.Status409Conflict, ApiResponse.Fail(ex.Message)),
            ValidationException ex => (StatusCodes.Status400BadRequest, ApiResponse.Fail(ex.Errors.SelectMany(e => e.Value).ToList())),
            BusinessRuleException ex => (StatusCodes.Status400BadRequest, ApiResponse.Fail(ex.Message)),
            ReferenceDataException ex => (StatusCodes.Status400BadRequest, ApiResponse.Fail(ex.Message)),
            ConcurrencyException ex => (StatusCodes.Status409Conflict, ApiResponse.Fail(ex.Message)),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, ApiResponse.Fail("Yetkisiz erişim")),
            _ => (StatusCodes.Status500InternalServerError, ApiResponse.Fail("Beklenmeyen bir hata oluştu"))
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
            _logger.LogError(exception, "Unhandled exception");
        else
            _logger.LogWarning(exception, "Handled exception: {Message}", exception.Message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(json);
    }
}

public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder builder)
        => builder.UseMiddleware<ExceptionHandlingMiddleware>();
}
