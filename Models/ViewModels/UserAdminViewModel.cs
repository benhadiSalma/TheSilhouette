namespace TheSilhouette.Models.ViewModels
{
    // Bevat enkel de gegevens die nodig zijn voor gebruikersbeheer.
    public class UserAdminViewModel
    {
        public string Id { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool EmailConfirmed { get; set; }

        public DateTimeOffset? LockoutEnd { get; set; }

        public List<string> Roles { get; set; } = new();

        public bool IsLocked =>
            LockoutEnd.HasValue &&
            LockoutEnd.Value > DateTimeOffset.UtcNow;
    }
}