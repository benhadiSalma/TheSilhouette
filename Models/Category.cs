using System.ComponentModel.DataAnnotations;

namespace TheSilhouette.Models
{
    // Vertegenwoordigt een kledingcategorie.
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        // Kledingstukken binnen deze categorie.
        public ICollection<ClothingItem> ClothingItems { get; set; }
            = new List<ClothingItem>();
    }
}