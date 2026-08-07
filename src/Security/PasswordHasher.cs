using Dotnet10.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Dotnet10.Security;

public sealed class PasswordHasher : IPasswordHasher
{
    private static readonly object DummyUser = new();
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(DummyUser, password);

    public bool Verify(string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(
            DummyUser,
            hashedPassword,
            providedPassword);

        return result == PasswordVerificationResult.Success;
    }
}


