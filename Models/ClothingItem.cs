using System.ComponentModel.DataAnnotations;

namespace TheSilhouette.Models
{
    // Vertegenwoordigt een kledingstuk in de garderobe.
    public class ClothingItem
    {
        [Key]
        public int Id { get; set; }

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
        public string Season { get; set; } = string.Empty;

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Verwijzing naar de kledingcategorie.
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        // Verwijzing naar de eigenaar.
        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;

        // Koppelingen met outfits.
        public ICollection<OutfitItem> OutfitItems { get; set; }
            = new List<OutfitItem>();
    }
}