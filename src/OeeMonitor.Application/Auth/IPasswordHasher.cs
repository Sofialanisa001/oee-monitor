namespace OeeMonitor.Application.Auth;

public interface IPasswordHasher
{
    bool Verify(string passwordHash, string password);
}