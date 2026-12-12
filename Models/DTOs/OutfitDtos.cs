using System.ComponentModel.DataAnnotations;

namespace TheSilhouette.Models.DTOs
{
    // Gegevens voor het aanmaken en wijzigen van outfits.
    public class OutfitInputDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(100)]
        public string? Occasion { get; set; }

        public bool IsFavorite { get; set; }

        [Required]
        [MinLength(1)]
        [MaxLength(100)]
        public List<int> ClothingItemIds { get; set; } = new();
    }

    // Kledingstukken die deel uitmaken van een outfit.
    public class OutfitClothingDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Color { get; set; } = string.Empty;

        public string? CategoryName { get; set; }

        public string? PhotoUrl { get; set; }
    }

    // Gegevens die de API terugstuurt naar MAUI.
    public class OutfitDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Occasion { get; set; }

        public bool IsFavorite { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<OutfitClothingDto> ClothingItems { get; set; }
            = new();
    }

    // Gegevens voor het aanpassen van de favorietenstatus.
    public class FavoriteInputDto
    {
        [Required]
        public bool? IsFavorite { get; set; }
    }
}