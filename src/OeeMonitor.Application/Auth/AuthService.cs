namespace OeeMonitor.Application.Auth;

public sealed class AuthService
{
    private readonly IUserStore _users;
    private readonly IPasswordHasher _hasher;
    private readonly ITokenIssuer _tokens;

    public AuthService(IUserStore users, IPasswordHasher hasher, ITokenIssuer tokens)
    {
        _users = users;
        _hasher = hasher;
        _tokens = tokens;
    }

    public async Task<AccessToken?> LoginAsync(LoginRequest request, DateTimeOffset now, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
        {
            return null;
        }

        var user = await _users.GetByUsernameAsync(request.Username.Trim(), ct);

        if (user is null || !user.IsActive || !_hasher.Verify(user.PasswordHash, request.Password))
        {
            return null;
        }

        return _tokens.Issue(user, now);
    }
}