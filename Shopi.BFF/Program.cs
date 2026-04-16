using AspNetCoreRateLimit;
using Microsoft.AspNetCore.Diagnostics;
using Shopi.Core.Exceptions;
using Shopi.Core.Interfaces;
using Shopi.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IBffHttpClient, BffHttpClient>();
builder.Services.AddHttpClient<BffHttpClient>();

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
            Endpoint = "POST:/api/v1/auth/login-admin",
            Period = "15m",
            Limit = 5
        },
        new()
        {
            Endpoint = "POST:/api/v1/auth/login-customer",
            Period = "15m",
            Limit = 5
        },
        // Registration: 3 per 15 minutes per IP
        new()
        {
            Endpoint = "POST:/api/v1/admin/register",
            Period = "15m",
            Limit = 3
        },
        // Resend confirmation: 3 per 15 minutes per IP
        new()
        {
            Endpoint = "POST:/api/v1/auth/resend-confirmation-email",
            Period = "15m",
            Limit = 3
        },
        // Global limit: 100 requests per minute per IP
        new()
        {
            Endpoint = "*",
            Period = "1m",
            Limit = 100
        }
    };
});
builder.Services.AddSingleton<IIpPolicyStore, MemoryCacheIpPolicyStore>();
builder.Services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
builder.Services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
builder.Services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();

var allowedOrigins = builder.Configuration.GetSection("AllowedCorsOrigins").Get<string[]>()
                     ?? (builder.Environment.IsDevelopment()
                         ? new[] { "http://localhost:4200" }
                         : Array.Empty<string>());

if (allowedOrigins.Length == 0 && !builder.Environment.IsDevelopment())
    throw new InvalidOperationException(
        "AllowedCorsOrigins is not configured. Set it via environment variable AllowedCorsOrigins__0, AllowedCorsOrigins__1, etc.");

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .WithMethods("GET", "POST", "PATCH", "DELETE")
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

var app = builder.Build();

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
    context.Response.Headers.Append("Strict-Transport-Security", "max-age=31536000; includeSubDomains");
    await next();
});

app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
