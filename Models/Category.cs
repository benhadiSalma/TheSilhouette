using System.ComponentModel.DataAnnotations;

namespace TheSilhouette.Models
{
    // Vertegenwoordigt een kledingcategorie.
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [StringLength(100, ErrorMessage = "ValidationLength")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "ValidationLength")]
        public string? Description { get; set; }

        // Kledingstukken binnen deze categorie.
        public ICollection<ClothingItem> ClothingItems { get; set; }
            = new List<ClothingItem>();
    }
}