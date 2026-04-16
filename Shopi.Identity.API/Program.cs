using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Shopi.Core.Exceptions;
using Shopi.Core.Interfaces;
using Shopi.Core.Security;
using Shopi.Core.Services;
using Shopi.Identity.API.Configs;
using Shopi.Identity.API.Services;
using Shopi.Identity.Infrastructure.Data;
using Shopi.Identity.Application.Interfaces;
using Shopi.Identity.Domain.Interfaces;
using Shopi.Identity.Infrastructure.Mappers;
using Shopi.Identity.Infrastructure.Services;
using Shopi.Identity.Infrastructure.Strategies.Email;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

// Fail fast if required secrets are not configured
if (!builder.Environment.IsDevelopment())
{
    EnvironmentValidator.ValidateRequired(builder.Configuration,
        "ConnectionStrings:DefaultConnection",
        "ConnectionStrings:RedisConnection",
        "JwtSettings:Secret",
        "SendGridApiKey",
        "SendGridSenderEmail",
        "SendGridTemplateId",
        "FrontendBaseUrl");
}

builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddTransient<IEmailStrategy, SendGridStrategy>();

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")));

builder.Services.AddTransient<CachingContext>();

builder.Services.AddScoped<IIdentityJwtService, IdentityJwtService>();
builder.Services.AddScoped<IBffHttpClient, BffHttpClient>();

builder.Services.AddHttpClient<BffHttpClient>();
builder.Services.AddScoped<IdentityJwtService>();
builder.Services.AddAutoMapper(typeof(UserMappingProfile));

builder.Services.AddDbContext<AppIdentityDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentityConfiguration();
builder.Services.AddJwtConfiguration(builder.Configuration);

builder.Services.AddMediatR(config =>
    config.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Rate limiting configuration
builder.Services.AddMemoryCache();
builder.Services.Configure<IpRateLimitOptions>(options =>
{
    options.EnableEndpointRateLimiting = true;
    options.StackBlockedRequests = false;
    options.RealIpHeader = "X-Forwarded-For";
    options.HttpStatusCode = 429;
    options.GeneralRules = new List<RateLimitRule>
    {
        // Login endpoints: 5 attempts per 15 minutes per IP
        new()
        {
            Endpoint = "POST:/Auth/login-admin",
            Period = "15m",
            Limit = 5
        },
        new()
        {
            Endpoint = "POST:/Auth/login-customer",
            Period = "15m",
            Limit = 5
        },
        // Registration: 3 per 15 minutes per IP
        new()
        {
            Endpoint = "POST:/Auth/register-customer",
            Period = "15m",
            Limit = 3
        },
        new()
        {
            Endpoint = "POST:/Auth/register-admin",
            Period = "15m",
            Limit = 3
        },
        // Resend confirmation: 3 per 15 minutes per IP
        new()
        {
            Endpoint = "POST:/Auth/resend-confirmation-email",
            Period = "15m",
            Limit = 3
        }
    };
});
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();

var allowedOrigins = builder.Configuration.GetSection("AllowedCorsOrigins").Get<string[]>()
                     ?? new[] { "http://shopi.bff:8080", "http://shopi.customer.api:8081" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins",
        corsBuilder =>
        {
            corsBuilder.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .WithMethods("GET", "POST", "PATCH", "DELETE");
        });
});

var app = builder.Build();

await IdentityConfig.InitializeRoles(app);

app.UseExceptionHandler(exBuilder =>
{
    exBuilder.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

        if (exception is CustomApiException apiException)
        {
            context.Response.StatusCode = apiException.StatusCode;
            context.Response.ContentType = "application/json";

            var problemDetails = apiException.ToProblemDetails();
            await context.Response.WriteAsJsonAsync(problemDetails);
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new { message = "Erro interno no servidor" });
        }
    });
});


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseIpRateLimiting();

app.UseHttpsRedirection();

// Security headers
app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "DENY");
    context.Response.Headers.Append("X-XSS-Protection", "0");
    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
    context.Response.Headers.Append("Content-Security-Policy", "default-src 'self'");
    await next();
});

app.UseCors("AllowSpecificOrigins");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
