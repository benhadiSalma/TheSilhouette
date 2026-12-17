using System.ComponentModel.DataAnnotations;

namespace TheSilhouette.Models.DTOs
{
    // Gegevens van een kledingcategorie.
    public class CategoryDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }

    // Gegevens voor het aanmaken en wijzigen van een categorie via de API.
    public class CategoryInputDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }

    // Gegevens voor het aanmaken en wijzigen van kleding.
    public class ClothingInputDto
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(50)]
        public string Color { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Brand { get; set; }

        [StringLength(30)]
        public string? Size { get; set; }

        [Required]
        [StringLength(30)]
        [RegularExpression(
            "^(Lente|Zomer|Herfst|Winter|Alle seizoenen)$")]
        public string Season { get; set; } = "Alle seizoenen";

        [StringLength(30)]
        [RegularExpression("^(Casual|Elegant|Sportief|Zakelijk|Klassiek|Streetwear)$")]
        public string? Style { get; set; }

        public bool IsFavorite { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
    }

    // Gegevens die de API naar de mobiele applicatie stuurt.
    public class ClothingDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string Color { get; set; } = string.Empty;

        public string? Brand { get; set; }

        public string? Size { get; set; }

        public string Season { get; set; } = string.Empty;

        public string? Style { get; set; }

        public bool IsFavorite { get; set; }

        public int CategoryId { get; set; }

        public string? CategoryName { get; set; }

        public string? PhotoUrl { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}