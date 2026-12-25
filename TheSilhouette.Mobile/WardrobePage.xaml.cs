using TheSilhouette.Models.DTOs;

namespace TheSilhouette.Mobile;

public partial class WardrobePage : ContentPage
{
    // De aanmeldpagina heeft de kleding al opgehaald via de API.
    // Elke ClothingDto wordt als één kledingstuk in de lijst weergegeven.
    public WardrobePage(IReadOnlyList<ClothingDto> kledingstukken)
    {
        InitializeComponent();
        WardrobeList.ItemsSource = kledingstukken;
    }
}