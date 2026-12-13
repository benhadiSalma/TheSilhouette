using System.ComponentModel.DataAnnotations;

namespace TheSilhouette.Models.ViewModels
{
    // Bevat de gegevens voor het samenstellen van een outfit.
    public class OutfitFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [StringLength(100, ErrorMessage = "ValidationLength")]
        [Display(Name = "Naam")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "ValidationLength")]
        [Display(Name = "Beschrijving")]
        public string? Description { get; set; }

        [StringLength(100, ErrorMessage = "ValidationLength")]
        [Display(Name = "Gelegenheid")]
        public string? Occasion { get; set; }

        [Display(Name = "Favoriet")]
        public bool IsFavorite { get; set; }

        [Display(Name = "Kledingstukken")]
        public List<int> ClothingItemIds { get; set; } = new();
    }
}