using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Shopi.Core.Security;

/// <summary>
/// Middleware that logs access to PII-returning endpoints for audit trail.
/// Logs the authenticated user, endpoint, and timestamp.
/// </summary>
public class PiiAccessLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PiiAccessLoggingMiddleware> _logger;
    private readonly HashSet<string> _piiEndpoints;

    public PiiAccessLoggingMiddleware(RequestDelegate next, ILogger<PiiAccessLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        _piiEndpoints = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "/customer/get-customer",
            "/customer/update",
            "/address/list",
            "/address/get",
            "/address/create",
            "/address/update",
            "/admin/get-data"
        };
    }

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);

        if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
        {
            var path = context.Request.Path.Value;
            if (path != null && _piiEndpoints.Any(e => path.Contains(e, StringComparison.OrdinalIgnoreCase)))
            {
                var userId = context.User?.FindFirst("sub")?.Value
                             ?? context.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                             ?? "anonymous";
                var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                _logger.LogInformation(
                    "PII_ACCESS: User={UserId} IP={IpAddress} Endpoint={Method} {Path} Status={StatusCode}",
                    userId, ip, context.Request.Method, path, context.Response.StatusCode);
            }
        }
    }
}
