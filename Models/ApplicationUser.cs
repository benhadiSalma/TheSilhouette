using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace TheSilhouette.Models
{
    // Uitbreiding van de standaard Identity-gebruiker.
    public class ApplicationUser : IdentityUser
    {
        // [PersonalData]: wordt meegenomen in de download van persoonsgegevens.
        [PersonalData]
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [PersonalData]
        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [PersonalData]
        [Required]
        [RegularExpression("^(nl|fr|en)$")]
        public string PreferredLanguage { get; set; } = "nl";

        [PersonalData]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Kledingstukken van de gebruiker.
        public ICollection<ClothingItem> ClothingItems { get; set; }
            = new List<ClothingItem>();

        // Outfits van de gebruiker.
        public ICollection<Outfit> Outfits { get; set; }
            = new List<Outfit>();
    }
}