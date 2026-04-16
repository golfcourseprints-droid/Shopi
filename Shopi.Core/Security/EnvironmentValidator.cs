namespace Shopi.Core.Security;

/// <summary>
/// Validates that required environment variables / configuration values are present at startup.
/// Call from Program.cs to fail fast if secrets are missing.
/// </summary>
public static class EnvironmentValidator
{
    public static void ValidateRequired(IConfiguration configuration, params string[] keys)
    {
        var missing = new List<string>();
        foreach (var key in keys)
        {
            var value = configuration[key];
            if (string.IsNullOrWhiteSpace(value))
                missing.Add(key);
        }

        if (missing.Count > 0)
            throw new InvalidOperationException(
                $"Required configuration values are missing: {string.Join(", ", missing)}. " +
                "Set them via environment variables (use __ as section separator, e.g. ConnectionStrings__DefaultConnection).");
    }
}
