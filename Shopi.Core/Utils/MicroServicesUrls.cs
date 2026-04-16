namespace Shopi.Core.Utils;

public static class MicroServicesUrls
{
    public static Uri AuthApiUrl { get; private set; }
    public static Uri CustomerApiUrl { get; private set; }
    public static Uri AdminApiUrl { get; private set; }
    public static Uri ProductApiUrl { get; private set; }
    public static Uri CategoryApiUrl { get; private set; }

    static MicroServicesUrls()
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("core.appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"core.appsettings.{environment}.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var isProduction = environment == "Production";

        AuthApiUrl = ResolveUrl(configuration, "Microservices:AuthApi",
            isProduction ? null : "http://localhost:5143/auth/");
        CustomerApiUrl = ResolveUrl(configuration, "Microservices:CustomerApi",
            isProduction ? null : "http://localhost:5118/customer/");
        AdminApiUrl = ResolveUrl(configuration, "Microservices:AdminApi",
            isProduction ? null : "http://localhost:5129/admin/");
        ProductApiUrl = ResolveUrl(configuration, "Microservices:ProductApi",
            isProduction ? null : "http://localhost:5186/product/");
        CategoryApiUrl = ResolveUrl(configuration, "Microservices:CategoryApi",
            isProduction ? null : "http://localhost:5186/category/");
    }

    private static Uri ResolveUrl(IConfiguration configuration, string key, string? devFallback)
    {
        var value = configuration[key];
        if (!string.IsNullOrWhiteSpace(value))
            return new Uri(value);

        if (devFallback != null)
            return new Uri(devFallback);

        throw new InvalidOperationException(
            $"Required configuration '{key}' is missing. Set it in core.appsettings.Production.json or via environment variables.");
    }
}
