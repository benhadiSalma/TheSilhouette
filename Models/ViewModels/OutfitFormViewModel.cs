using System.ComponentModel.DataAnnotations;

namespace TheSilhouette.Models.ViewModels
{
    // Bevat de gegevens voor het samenstellen van een outfit.
    public class OutfitFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Naam")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Beschrijving")]
        public string? Description { get; set; }

        [StringLength(100)]
        [Display(Name = "Gelegenheid")]
        public string? Occasion { get; set; }

        [Display(Name = "Favoriet")]
        public bool IsFavorite { get; set; }

        [Display(Name = "Kledingstukken")]
        public List<int> ClothingItemIds { get; set; } = new();
    }
}