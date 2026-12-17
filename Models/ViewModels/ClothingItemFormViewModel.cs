using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TheSilhouette.Models.ViewModels
{
    // Bevat enkel de gegevens die de gebruiker mag invoeren.
    public class ClothingItemFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [StringLength(100, ErrorMessage = "ValidationLength")]
        [Display(Name = "Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "ValidationLength")]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [StringLength(50, ErrorMessage = "ValidationLength")]
        [Display(Name = "Color")]
        public string Color { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "ValidationLength")]
        [Display(Name = "Brand")]
        public string? Brand { get; set; }

        [StringLength(30, ErrorMessage = "ValidationLength")]
        [Display(Name = "Size")]
        public string? Size { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [StringLength(30, ErrorMessage = "ValidationLength")]
        [RegularExpression(
            "^(Lente|Zomer|Herfst|Winter|Alle seizoenen)$")]
        [Display(Name = "Season")]
        public string Season { get; set; } = "Alle seizoenen";

        // Optionele stijl uit een vaste lijst.
        [StringLength(30, ErrorMessage = "ValidationLength")]
        [RegularExpression("^(Casual|Elegant|Sportief|Zakelijk|Klassiek|Streetwear)$",
            ErrorMessage = "ValidationPattern")]
        [Display(Name = "Style")]
        public string? Style { get; set; }

        // Markeert het kledingstuk als favoriet.
        [Display(Name = "FavoriteLabel")]
        public bool IsFavorite { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "SelectCategory")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Display(Name = "Photo")]
        public IFormFile? Image { get; set; }
    }
}