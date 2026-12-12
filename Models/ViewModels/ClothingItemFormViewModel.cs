using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TheSilhouette.Models.ViewModels
{
    // Bevat enkel de gegevens die de gebruiker mag invoeren.
    public class ClothingItemFormViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Naam")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Beschrijving")]
        public string? Description { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Kleur")]
        public string Color { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Merk")]
        public string? Brand { get; set; }

        [StringLength(30)]
        [Display(Name = "Maat")]
        public string? Size { get; set; }

        [Required]
        [StringLength(30)]
        [RegularExpression(
            "^(Lente|Zomer|Herfst|Winter|Alle seizoenen)$")]
        [Display(Name = "Seizoen")]
        public string Season { get; set; } = "Alle seizoenen";

        [Range(1, int.MaxValue,
            ErrorMessage = "Selecteer een categorie.")]
        [Display(Name = "Categorie")]
        public int CategoryId { get; set; }

        [Display(Name = "Foto")]
        public IFormFile? Image { get; set; }
    }
}