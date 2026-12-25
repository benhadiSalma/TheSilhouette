using TheSilhouette.Models.DTOs;

namespace TheSilhouette.Mobile;

public partial class OutfitsPage : ContentPage
{
    // De pagina ontvangt de outfits met hun bijbehorende kledingstukken.
    public OutfitsPage(IReadOnlyList<OutfitDto> outfits)
    {
        InitializeComponent();
        OutfitsList.ItemsSource = outfits;
    }
}