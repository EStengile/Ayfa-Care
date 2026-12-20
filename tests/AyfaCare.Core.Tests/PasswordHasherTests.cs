using AyfaCare.Core.Security;
using Xunit;

namespace AyfaCare.Core.Tests;

public class PasswordHasherTests
{
    [Fact]
    public void Verify_ReturnsTrue_ForCorrectPassword()
    {
        string hash = PasswordHasher.Hash("Correct-Horse-9");
        Assert.True(PasswordHasher.Verify("Correct-Horse-9", hash));
    }

    [Fact]
    public void Verify_ReturnsFalse_ForWrongPassword()
    {
        string hash = PasswordHasher.Hash("Correct-Horse-9");
        Assert.False(PasswordHasher.Verify("correct-horse-9", hash));
    }

    [Fact]
    public void Hash_UsesRandomSalt()
    {
        Assert.NotEqual(PasswordHasher.Hash("Same-Password-1"), PasswordHasher.Hash("Same-Password-1"));
    }

    [Fact]
    public void Hash_DoesNotContainPlainTextPassword()
    {
        Assert.DoesNotContain("Secret123", PasswordHasher.Hash("Secret123"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not-a-hash")]
    [InlineData("abc.def.ghi")]
    [InlineData("1000.!!!.###")]
    public void Verify_ReturnsFalse_ForMalformedStoredHash(string stored)
    {
        Assert.False(PasswordHasher.Verify("anything", stored));
    }

    [Fact]
    public void Verify_HonoursIterationCountStoredInHash()
    {
        string hash = PasswordHasher.Hash("Low-Cost-1", iterations: 1_000);
        Assert.StartsWith("1000.", hash);
        Assert.True(PasswordHasher.Verify("Low-Cost-1", hash));
    }
}

public class SeedDataTests
{
    // The demo hashes in database/02_seed.sql were generated outside .NET (Python hashlib.pbkdf2_hmac).
    // Verifying them here proves the stored format is standard PBKDF2-HMAC-SHA256.
    [Theory]
    [InlineData("Demo@1234", "100000.bfPA8rdqNT6zWL2zJ3WNng==.E4VB/GRz0p6VjJ1azvKbNpGFewK0X9txUOAy0hn8v48=")]
    [InlineData("Admin@1234", "100000.Q6JdiN0Vs5AjIIg9vKDQGg==.Q1xkq53lcfBz03tYCmsm8PTED69GRqmyNoZuFkuBz1g=")]
    public void SeedScriptHashes_VerifyWithDemoPasswords(string password, string hash)
    {
        Assert.True(PasswordHasher.Verify(password, hash));
    }
}
