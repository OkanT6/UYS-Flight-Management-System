using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ReferenceManager.API.Middleware;
using ReferenceManager.Application.Mappings;
using ReferenceManager.Application.Validators.Airlines;
using ReferenceManager.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// ==================== SERVICES ====================

// Controllers
builder.Services.AddControllers();

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateAirlineDtoValidator>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Infrastructure (DbContext, Redis, Repositories, Services)
builder.Services.AddInfrastructure(builder.Configuration);

// JWT Authentication - IdentityService ile ayný key kullanýlýyor
var jwtKey = builder.Configuration["Jwt:Key"] ?? "UYS-Super-Secret-Key-2024-Bu-En-Az-32-Karakter-Olmali!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "UYS-IdentityService";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "UYS-API";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        // TokenValidationParameters içine ekle:
        ClockSkew = TimeSpan.Zero,
        // EKLE - Bu satýrlarý:
        RoleClaimType = System.Security.Claims.ClaimTypes.Role,
        NameClaimType = System.Security.Claims.ClaimTypes.Name


    };

    // AddJwtBearer içine, TokenValidationParameters'dan sonra ekle:

    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var authHeader = context.Request.Headers.Authorization.ToString();
            Console.WriteLine($"[JWT] OnMessageReceived - Auth Header: {(string.IsNullOrEmpty(authHeader) ? "EMPTY!" : authHeader.Substring(0, Math.Min(50, authHeader.Length)))}...");
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"[JWT] AUTHENTICATION FAILED!");
            Console.WriteLine($"[JWT] Error: {context.Exception.Message}");
            Console.WriteLine($"[JWT] Exception Type: {context.Exception.GetType().Name}");
            if (context.Exception.InnerException != null)
            {
                Console.WriteLine($"[JWT] Inner Exception: {context.Exception.InnerException.Message}");
            }
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine($"[JWT] TOKEN VALIDATED SUCCESSFULLY!");
            var claims = context.Principal?.Claims.Select(c => $"{c.Type}={c.Value}");
            Console.WriteLine($"[JWT] Claims: {string.Join(", ", claims ?? Array.Empty<string>())}");
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            Console.WriteLine($"[JWT] CHALLENGE - 401 will be returned!");
            Console.WriteLine($"[JWT] Error: {context.Error}");
            Console.WriteLine($"[JWT] ErrorDescription: {context.ErrorDescription}");
            return Task.CompletedTask;
        }
    };
});



builder.Services.AddAuthorization();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ReferenceManager API",
        Version = "v1",
        Description = "UYS Reference Data Management API - Havayolu, Ýstasyon, Uçak Tipi, Rota yönetimi",
        Contact = new OpenApiContact
        {
            Name = "UYS Team",
            Email = "support@uys.com"
        }
    });

    // JWT Bearer token için Swagger ayarý
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT token giriniz (Bearer prefix otomatik eklenir)",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ==================== APP ====================

var app = builder.Build();

// Exception Handling Middleware (en üstte olmalý)
app.UseExceptionHandling();

// Swagger (Development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ReferenceManager API v1");
        c.RoutePrefix = "swagger";
    });
}

// CORS
app.UseCors("AllowAll");

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Map Controllers
app.MapControllers();

// Startup Log
app.Logger.LogInformation("========================================");
app.Logger.LogInformation("ReferenceManager API baþlatýldý");
app.Logger.LogInformation("HTTP:  http://localhost:5006");
app.Logger.LogInformation("HTTPS: https://localhost:5007");
app.Logger.LogInformation("Swagger: http://localhost:5006/swagger");
app.Logger.LogInformation("========================================");

app.Run();
