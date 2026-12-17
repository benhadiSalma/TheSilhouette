namespace TheSilhouette.Services;

// Eenvoudig quotum voor de AI-beeldanalyse (Gemini).
// Het quotum wordt in het geheugen bijgehouden en verdwijnt bij een herstart:
// dit volstaat voor een demo, maar vervangt geen echte productiequota.
// De service wordt als singleton geregistreerd in Program.cs.
public sealed class LensQuota
{
    // Maximum aantal analyses per uur voor alle gebruikers samen.
    private const int MaxRequestsTotal = 30;

    // Maximum aantal analyses per uur voor één gebruiker.
    private const int MaxRequestsPerUser = 5;

    // Slot om gelijktijdige aanvragen veilig te verwerken (thread safety).
    private readonly object gate = new();

    // Lijst met (gebruiker, tijdstip) van de recente aanvragen.
    private readonly List<(string User, DateTimeOffset Time)> requests = [];

    // Geeft true terug als de gebruiker nog een analyse mag uitvoeren.
    public bool TryAcquire(string user)
    {
        lock (gate)
        {
            var now = DateTimeOffset.UtcNow;

            // Verwijdert aanvragen die ouder zijn dan één uur.
            requests.RemoveAll(x => now - x.Time >= TimeSpan.FromHours(1));

            // Controleert de globale limiet en de limiet per gebruiker.
            if (requests.Count >= MaxRequestsTotal ||
                requests.Count(x => x.User == user) >= MaxRequestsPerUser)
            {
                return false;
            }

            // Registreert deze aanvraag.
            requests.Add((user, now));

            return true;
        }
    }
}
