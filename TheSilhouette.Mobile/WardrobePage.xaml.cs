using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TheSilhouette.Models.DTOs;

namespace TheSilhouette.Mobile;

public partial class WardrobePage : ContentPage
{
    private bool loadingOutfits;

    // Beide versies van de pagina tonen dezelfde lijst met kledingstukken.
    private WardrobePage(IReadOnlyList<ClothingDto> kledingstukken)
    {
        InitializeComponent();
        WardrobeList.ItemsSource = kledingstukken;
    }

    // Online: haal de outfits van de aangemelde gebruiker op via de API.
    public WardrobePage(IReadOnlyList<ClothingDto> kledingstukken,
                        HttpClient api, string accessToken, string email)
        : this(kledingstukken)
    {
        AddOutfitsButton(() => OpenOnlineOutfitsAsync(api, accessToken, email));
    }

    // Offline: lees alleen de opgeslagen outfits van dit account.
    public WardrobePage(IReadOnlyList<ClothingDto> kledingstukken, string account)
        : this(kledingstukken)
    {
        AddOutfitsButton(() => OpenOfflineOutfitsAsync(account));
    }

    private void AddOutfitsButton(Func<Task> openOutfits)
    {
        var button = new ToolbarItem { Text = "Mes tenues" };

        button.Clicked += async (_, _) =>
        {
            // Een dubbele klik mag maar één pagina openen.
            if (loadingOutfits)
                return;

            loadingOutfits = true;
            try
            {
                await openOutfits();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Outfits openen mislukt: {ex.GetType().Name}");

                await DisplayAlertAsync(
                    "Mes tenues", "Impossible d’ouvrir les tenues. Réessaie.", "OK");
            }
            finally
            {
                loadingOutfits = false;
            }
        };

        ToolbarItems.Add(button);
    }

    private async Task OpenOnlineOutfitsAsync(
        HttpClient api, string accessToken, string email)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "api/outfits");
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await api.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var message = response.StatusCode switch
            {
                HttpStatusCode.Unauthorized => "Ta session a expiré. Reconnecte-toi.",
                HttpStatusCode.Forbidden => "Ton compte n’a pas accès aux tenues.",
                _ => $"Impossible de charger les tenues (HTTP {(int)response.StatusCode})."
            };

            await DisplayAlertAsync("Mes tenues", message, "OK");
            return;
        }

        var outfits = await response.Content.ReadFromJsonAsync<List<OutfitDto>>();
        if (outfits is null)
        {
            await DisplayAlertAsync("Mes tenues", "La réponse de l’API est vide.", "OK");
            return;
        }

        try
        {
            // Een geldige lege lijst vervangt ook de vorige lokale kopie.
            await OutfitCache.SaveAsync(email, outfits);
        }
        catch (Exception ex)
        {
            // De gebruiker kan de online outfits ook bij een schrijffout bekijken.
            System.Diagnostics.Debug.WriteLine(
                $"Outfits opslaan mislukt: {ex.GetType().Name}");

            await DisplayAlertAsync(
                "Mode hors ligne",
                "Tes tenues sont chargées, mais leur sauvegarde sur cet appareil a échoué.",
                "OK");
        }

        await Navigation.PushAsync(new OutfitsPage(outfits));
    }

    private async Task OpenOfflineOutfitsAsync(string account)
    {
        var outfits = await OutfitCache.LoadAsync(account);

        if (outfits is null)
        {
            await DisplayAlertAsync(
                "Mes tenues",
                "Ouvre d’abord « Mes tenues » en ligne pour enregistrer tes tenues.",
                "OK");
            return;
        }

        await Navigation.PushAsync(new OutfitsPage(outfits)
        {
            Title = "Mes tenues · Hors ligne"
        });
    }
}