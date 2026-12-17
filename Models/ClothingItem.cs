using System.ComponentModel.DataAnnotations;

namespace TheSilhouette.Models
{
    // Vertegenwoordigt een kledingstuk in de garderobe.
    public class ClothingItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [StringLength(100, ErrorMessage = "ValidationLength")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "ValidationLength")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [StringLength(50, ErrorMessage = "ValidationLength")]
        public string Color { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "ValidationLength")]
        public string? Brand { get; set; }

        [StringLength(30, ErrorMessage = "ValidationLength")]
        public string? Size { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [StringLength(30, ErrorMessage = "ValidationLength")]
        public string Season { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "ValidationLength")]
        public string? ImageUrl { get; set; }

        // Stijl van het kledingstuk (optioneel, vaste keuzelijst).
        [StringLength(30, ErrorMessage = "ValidationLength")]
        [RegularExpression("^(Casual|Elegant|Sportief|Zakelijk|Klassiek|Streetwear)$",
            ErrorMessage = "ValidationPattern")]
        public string? Style { get; set; }

        // Geeft aan of het kledingstuk een favoriet is.
        public bool IsFavorite { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Verwijzing naar de kledingcategorie.
        [Range(1, int.MaxValue, ErrorMessage = "ValidationRange")]
        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        // Verwijzing naar de eigenaar.
        [Required(ErrorMessage = "ValidationRequired")]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;

        // Koppelingen met outfits.
        public ICollection<OutfitItem> OutfitItems { get; set; }
            = new List<OutfitItem>();
    }
}