using Microsoft.AspNetCore.Diagnostics;
using Shopi.BFF.Middleware;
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

// CORS: explicit origin allowlist with credentials (required for cookie auth).
// Additional origins can be configured via CorsOrigins__0, CorsOrigins__1, etc.
var allowedOrigins = builder.Configuration.GetSection("CorsOrigins").Get<string[]>()
                     ?? new[] { "http://localhost:4200" };

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

var app = builder.Build();

app.UseExceptionHandler(builder =>
{
    builder.Run(async context =>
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
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseCors("AllowFrontend");

// CSRF protection: validate double-submit cookie on state-changing requests.
// Auth endpoints (/api/v1/auth/*) are exempt since they issue the cookie.
// Swagger endpoints are exempt for development convenience.
app.UseWhen(
    context => !context.Request.Path.StartsWithSegments("/api/v1/auth") &&
               !context.Request.Path.StartsWithSegments("/swagger"),
    branch => branch.UseMiddleware<CsrfMiddleware>());

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();