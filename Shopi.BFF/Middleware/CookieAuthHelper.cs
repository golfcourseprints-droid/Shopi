namespace Shopi.BFF.Middleware;

/// <summary>
/// Centralises cookie names, options, and attach/clear helpers for JWT + CSRF cookies.
/// </summary>
public static class CookieAuthHelper
{
    public const string AuthCookieName = "access_token";
    public const int MaxAgeHours = 4; // matches JWT TTL in Identity API

    /// <summary>
    /// Sets the httpOnly JWT cookie and the readable CSRF cookie.
    /// </summary>
    public static void SetAuthCookies(HttpResponse response, string jwt, bool isProduction)
    {
        var authOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = isProduction,
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromHours(MaxAgeHours),
            Path = "/"
        };

        response.Cookies.Append(AuthCookieName, jwt, authOptions);

        var csrfOptions = new CookieOptions
        {
            HttpOnly = false, // must be readable by JS
            Secure = isProduction,
            SameSite = SameSiteMode.Lax,
            MaxAge = TimeSpan.FromHours(MaxAgeHours),
            Path = "/"
        };

        response.Cookies.Append(CsrfMiddleware.CsrfCookieName, CsrfMiddleware.GenerateToken(), csrfOptions);
    }

    /// <summary>
    /// Clears both the auth and CSRF cookies.
    /// </summary>
    public static void ClearAuthCookies(HttpResponse response)
    {
        var expired = new CookieOptions
        {
            MaxAge = TimeSpan.Zero,
            Path = "/"
        };

        response.Cookies.Delete(AuthCookieName, expired);
        response.Cookies.Delete(CsrfMiddleware.CsrfCookieName, expired);
    }

    /// <summary>
    /// Reads the JWT from the cookie first, falling back to the Authorization: Bearer header.
    /// </summary>
    public static string? GetJwt(HttpRequest request)
    {
        // Cookie first
        if (request.Cookies.TryGetValue(AuthCookieName, out var cookieToken) &&
            !string.IsNullOrEmpty(cookieToken))
        {
            return cookieToken;
        }

        // Bearer header fallback (for programmatic/API clients)
        var authHeader = request.Headers["Authorization"].ToString();
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return authHeader["Bearer ".Length..].Trim();
        }

        return null;
    }
}
