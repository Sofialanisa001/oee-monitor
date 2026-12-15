using Microsoft.EntityFrameworkCore;

using OeeMonitor.Application.Auth;
using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Infrastructure.Persistence;

public sealed class UserStore : IUserStore
{
    private readonly OeeDbContext _db;

    public UserStore(OeeDbContext db)
    {
        _db = db;
    }

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct)
        => _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username, ct);
}