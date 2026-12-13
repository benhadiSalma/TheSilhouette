using System.ComponentModel.DataAnnotations;


namespace TheSilhouette.Models.DTOs
{
    // Gegevens voor registratie via de REST API.
    public class ApiRegisterDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(nl|fr|en)$")]
        public string PreferredLanguage { get; set; } = "nl";
    }

    // Gegevens voor authenticatie via de REST API.
    public class ApiLoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
    // Gegevens voor het vernieuwen van authenticatietokens.
    public class ApiRefreshDto
    {
        [Required]
        [StringLength(8192)]
        public string RefreshToken { get; set; } = string.Empty;
    }

    // Veilige gebruikersgegevens voor de mobiele applicatie.
    public class ApiUserDto
    {
        public string Id { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PreferredLanguage { get; set; } = "nl";

        public bool EmailConfirmed { get; set; }

        public IList<string> Roles { get; set; } = new List<string>();
    }
}