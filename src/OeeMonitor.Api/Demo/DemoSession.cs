namespace OeeMonitor.Api.Demo;

public sealed class DemoSession
{
    public static readonly TimeSpan Duration = TimeSpan.FromMinutes(10);

    // singleton compartido entre requests y el worker
    private readonly Lock _lock = new();
    private DateTimeOffset? _endsAt;

    public bool TryStart(DateTimeOffset now, out DateTimeOffset endsAt)
    {
        lock (_lock)
        {
            if (_endsAt is { } current && current > now)
            {
                endsAt = current;
                return false;
            }

            endsAt = now + Duration;
            _endsAt = endsAt;
            return true;
        }
    }

    public DateTimeOffset? GetEndsAt(DateTimeOffset now)
    {
        lock (_lock)
        {
            return _endsAt > now ? _endsAt : null;
        }
    }
}