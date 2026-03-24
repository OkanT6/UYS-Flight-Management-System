using System.Net;
using System.Text.Json;
using ReferenceManager.Application.DTOs.Common;
using ReferenceManager.Application.Exceptions;

namespace ReferenceManager.API.Middleware;

/// <summary>
/// Global exception handling middleware
/// Tüm hataları yakalar ve standart ApiResponse formatında döndürür
/// </summary>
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
        var (statusCode, message) = exception switch
        {
            NotFoundException => (HttpStatusCode.NotFound, exception.Message),
            DuplicateException => (HttpStatusCode.Conflict, exception.Message),
            ValidationException validationEx => (HttpStatusCode.BadRequest, GetValidationMessage(validationEx)),
            BusinessRuleException => (HttpStatusCode.BadRequest, exception.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Yetkisiz erişim"),
            _ => (HttpStatusCode.InternalServerError, "Beklenmeyen bir hata oluştu")
        };

        // Loglama
        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Beklenmeyen hata: {Message}", exception.Message);
        }
        else
        {
            _logger.LogWarning("İşlem hatası: {StatusCode} - {Message}", statusCode, message);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = ApiResponse.Fail(message);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }

    private static string GetValidationMessage(ValidationException ex)
    {
        if (ex.Errors == null || ex.Errors.Count == 0) return ex.Message;

        var errors = ex.Errors.SelectMany(e => e.Value.Select(v => $"{e.Key}: {v}"));
        return string.Join("; ", errors);
    }
}

/// <summary>
/// Middleware extension
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
