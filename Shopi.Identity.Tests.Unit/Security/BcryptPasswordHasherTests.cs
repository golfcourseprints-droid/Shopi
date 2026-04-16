using Microsoft.AspNetCore.Identity;
using Shopi.Identity.API.Security;

namespace Shopi.Identity.Tests.Unit.Security;

public class BcryptPasswordHasherTests
{
    private readonly BcryptPasswordHasher<IdentityUser> _hasher = new();
    private readonly IdentityUser _user = new() { Id = "test-user-id", UserName = "test@test.com" };

    [Fact]
    public void HashPassword_ShouldReturnBcryptHash()
    {
        var hash = _hasher.HashPassword(_user, "MyPassword123");

        Assert.StartsWith("$2", hash);
        Assert.True(hash.Length > 50);
    }

    [Fact]
    public void VerifyHashedPassword_ShouldReturnSuccess_ForCorrectPassword()
    {
        var hash = _hasher.HashPassword(_user, "MyPassword123");
        var result = _hasher.VerifyHashedPassword(_user, hash, "MyPassword123");

        Assert.Equal(PasswordVerificationResult.Success, result);
    }

    [Fact]
    public void VerifyHashedPassword_ShouldReturnFailed_ForWrongPassword()
    {
        var hash = _hasher.HashPassword(_user, "MyPassword123");
        var result = _hasher.VerifyHashedPassword(_user, hash, "WrongPassword");

        Assert.Equal(PasswordVerificationResult.Failed, result);
    }

    [Fact]
    public void VerifyHashedPassword_ShouldReturnRehashNeeded_ForLegacyPbkdf2Hash()
    {
        // Generate a legacy PBKDF2 hash using the default hasher
        var legacyHasher = new PasswordHasher<IdentityUser>();
        var legacyHash = legacyHasher.HashPassword(_user, "MyPassword123");

        var result = _hasher.VerifyHashedPassword(_user, legacyHash, "MyPassword123");

        Assert.Equal(PasswordVerificationResult.SuccessRehashNeeded, result);
    }

    [Fact]
    public void HashPassword_ShouldUseWorkFactor12()
    {
        var hash = _hasher.HashPassword(_user, "TestPassword");

        // BCrypt hash format: $2a$12$... where 12 is the work factor
        Assert.Contains("$12$", hash);
    }

    [Fact]
    public void HashPassword_ShouldProduceDifferentHashes_ForSamePassword()
    {
        var hash1 = _hasher.HashPassword(_user, "MyPassword123");
        var hash2 = _hasher.HashPassword(_user, "MyPassword123");

        Assert.NotEqual(hash1, hash2);
    }
}
