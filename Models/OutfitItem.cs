namespace TheSilhouette.Models
{
    // Koppelt kledingstukken aan outfits.
    // Deze klasse vormt de many-to-many-relatie.
    public class OutfitItem
    {
        public int OutfitId { get; set; }

        public Outfit Outfit { get; set; } = null!;

        public int ClothingItemId { get; set; }

        public ClothingItem ClothingItem { get; set; } = null!;
    }
}