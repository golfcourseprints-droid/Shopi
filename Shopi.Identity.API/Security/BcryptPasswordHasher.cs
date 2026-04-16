using Microsoft.AspNetCore.Identity;

namespace Shopi.Identity.API.Security;

/// <summary>
/// Custom password hasher that uses BCrypt with cost factor 12 instead of the default PBKDF2.
/// Supports verifying legacy PBKDF2 hashes for backwards compatibility during migration.
/// </summary>
public class BcryptPasswordHasher<TUser> : IPasswordHasher<TUser> where TUser : class
{
    private const int WorkFactor = 12;
    private readonly PasswordHasher<TUser> _legacyHasher = new();

    public string HashPassword(TUser user, string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: WorkFactor);
    }

    public PasswordVerificationResult VerifyHashedPassword(TUser user, string hashedPassword, string providedPassword)
    {
        if (IsBcryptHash(hashedPassword))
        {
            return BCrypt.Net.BCrypt.Verify(providedPassword, hashedPassword)
                ? PasswordVerificationResult.Success
                : PasswordVerificationResult.Failed;
        }

        // Legacy PBKDF2 hash from ASP.NET Identity — verify and signal rehash needed
        var legacyResult = _legacyHasher.VerifyHashedPassword(user, hashedPassword, providedPassword);
        if (legacyResult == PasswordVerificationResult.Success)
            return PasswordVerificationResult.SuccessRehashNeeded;

        return legacyResult;
    }

    private static bool IsBcryptHash(string hash)
    {
        return hash.StartsWith("$2a$") || hash.StartsWith("$2b$") || hash.StartsWith("$2y$");
    }
}
