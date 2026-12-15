using Microsoft.AspNetCore.Identity;

using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Auth;

public sealed class PasswordHasher : Application.Auth.IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public bool Verify(string passwordHash, string password)
    {
        var result = _hasher.VerifyHashedPassword(null!, passwordHash, password);  // Identity no usa el usuario para verificar
        return result != PasswordVerificationResult.Failed;  // SuccessRehashNeeded también es contraseña correcta
    }
}