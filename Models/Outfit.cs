using System.ComponentModel.DataAnnotations;

namespace TheSilhouette.Models
{
    // Vertegenwoordigt een samengestelde outfit.
    public class Outfit
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [StringLength(100, ErrorMessage = "ValidationLength")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "ValidationLength")]
        public string? Description { get; set; }

        [StringLength(100, ErrorMessage = "ValidationLength")]
        public string? Occasion { get; set; }

        // Geeft aan of de outfit een favoriet is.
        public bool IsFavorite { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Verwijzing naar de eigenaar van de outfit.
        [Required(ErrorMessage = "ValidationRequired")]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;

        // Kledingstukken waaruit de outfit bestaat.
        public ICollection<OutfitItem> OutfitItems { get; set; }
            = new List<OutfitItem>();
    }
}