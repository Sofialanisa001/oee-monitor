using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Application.Auth;

public interface IUserStore
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct);
}
