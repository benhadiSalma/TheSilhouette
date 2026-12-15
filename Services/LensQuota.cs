namespace TheSilhouette.Services;

// Tijdelijk procesgebonden quotum voor een demo; geen vervanging voor productiequota.
public sealed class LensQuota
{
    private readonly object gate = new();
    private readonly List<(string User, DateTimeOffset Time)> requests = [];
    public bool TryAcquire(string user)
    {
        lock (gate)
        {
            var now = DateTimeOffset.UtcNow;
            requests.RemoveAll(x => now - x.Time >= TimeSpan.FromHours(1));
            if (requests.Count >= 30 || requests.Count(x => x.User == user) >= 5) return false;
            requests.Add((user, now));
            return true;
        }
    }
}
