using OeeMonitor.Domain.Entities;

namespace OeeMonitor.Application.Auth;

public interface ITokenIssuer
{
    AccessToken Issue(User user, DateTimeOffset now);
}