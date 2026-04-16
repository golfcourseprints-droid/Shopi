using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shopi.BFF.DTOs.User;
using Shopi.BFF.Middleware;
using Shopi.Core.Services;
using Shopi.Core.Utils;

namespace Shopi.BFF.Controllers.Users;

[ApiController]
[Route("/api/v1/auth")]
[Tags("Authentication")]
public class BffAuthController : ControllerBase
{
    private readonly BffHttpClient _httpClient;
    private readonly IWebHostEnvironment _env;

    public BffAuthController(BffHttpClient httpClient, IWebHostEnvironment env)
    {
        _httpClient = httpClient;
        _env = env;
    }

    /// <summary>
    /// Admin login. Sets JWT as httpOnly cookie; Bearer fallback is supported on
    /// all authenticated BFF endpoints for programmatic/API clients.
    /// </summary>
    [HttpPost("login-admin")]
    public async Task<IActionResult> LoginAdmin([FromBody] LoginUserDto dto)
    {
        var userResponse = await _httpClient.PostJsonAsync(MicroServicesUrls.AuthApiUrl, "login-admin", dto);
        if (!userResponse.IsSuccessStatusCode)
        {
            var errorContent = await userResponse.Content.ReadAsStringAsync();
            var deserializedErrorContent = JsonConvert.DeserializeObject<ErrorModel>(errorContent);
            return StatusCode(deserializedErrorContent.Status, deserializedErrorContent);
        }

        var jwt = await userResponse.Content.ReadAsStringAsync();
        CookieAuthHelper.SetAuthCookies(Response, jwt, !_env.IsDevelopment());
        return Ok(new { message = "Login successful." });
    }

    /// <summary>
    /// Confirm email. Sets JWT as httpOnly cookie on success.
    /// </summary>
    [HttpPost("confirm-email")]
    public async Task<IActionResult> ConfirmEmail([FromQuery] string token)
    {
        var userResponse = await _httpClient.PostJsonAsyncWithoutData(MicroServicesUrls.AuthApiUrl, "confirm-email",
            new Dictionary<string, string> { { "token", token } });
        if (!userResponse.IsSuccessStatusCode)
        {
            var errorContent = await userResponse.Content.ReadAsStringAsync();
            var deserializedErrorContent = JsonConvert.DeserializeObject<ErrorModel>(errorContent);
            return StatusCode(deserializedErrorContent.Status, deserializedErrorContent);
        }

        var jwt = await userResponse.Content.ReadAsStringAsync();
        CookieAuthHelper.SetAuthCookies(Response, jwt, !_env.IsDevelopment());
        return Ok(new { message = "Email confirmed." });
    }

    [HttpPost("resend-confirmation-email")]
    public async Task<IActionResult> ResendConfirmationEmail([FromQuery] string token)
    {
        var userResponse = await _httpClient.PostJsonAsyncWithoutData(MicroServicesUrls.AuthApiUrl,
            "resend-confirmation-email",
            new Dictionary<string, string> { { "token", token } });
        if (!userResponse.IsSuccessStatusCode)
        {
            var errorContent = await userResponse.Content.ReadAsStringAsync();
            var deserializedErrorContent = JsonConvert.DeserializeObject<ErrorModel>(errorContent);
            return StatusCode(deserializedErrorContent.Status, deserializedErrorContent);
        }

        return NoContent();
    }


    /// <summary>
    /// Customer login. Sets JWT as httpOnly cookie; Bearer fallback is supported on
    /// all authenticated BFF endpoints for programmatic/API clients.
    /// </summary>
    [HttpPost("login-customer")]
    public async Task<IActionResult> LoginCustomer([FromBody] LoginUserDto dto)
    {
        var userResponse = await _httpClient.PostJsonAsync(MicroServicesUrls.AuthApiUrl, "login-customer", dto);
        if (!userResponse.IsSuccessStatusCode)
        {
            var errorContent = await userResponse.Content.ReadAsStringAsync();
            var deserializedErrorContent = JsonConvert.DeserializeObject<ErrorModel>(errorContent);
            return StatusCode(deserializedErrorContent.Status, deserializedErrorContent);
        }

        var jwt = await userResponse.Content.ReadAsStringAsync();
        CookieAuthHelper.SetAuthCookies(Response, jwt, !_env.IsDevelopment());
        return Ok(new { message = "Login successful." });
    }

    /// <summary>
    /// Logout. Clears auth and CSRF cookies.
    /// </summary>
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        CookieAuthHelper.ClearAuthCookies(Response);
        return Ok(new { message = "Logged out." });
    }
}