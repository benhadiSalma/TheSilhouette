using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Maui.Storage;
using TheSilhouette.Models.DTOs;

namespace TheSilhouette.Mobile;

public partial class MainPage : ContentPage
{
    // Tijdens de Windows-test draait de web-API op dezelfde computer.
    private static readonly HttpClient Api = new()
    {
        BaseAddress = new Uri("https://localhost:7001/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        var email = EmailEntry.Text?.Trim();
        var password = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
        {
            StatusLabel.Text = "Saisis ton adresse e-mail et ton mot de passe.";
            return;
        }

        // Voorkomt dat een dubbele klik twee aanmeldverzoeken verstuurt.
        LoginButton.IsEnabled = false;
        StatusLabel.Text = "Connexion en cours…";

        try
        {
            var login = new ApiLoginDto { Email = email, Password = password };
            using var response = await Api.PostAsJsonAsync("api/auth/login", login);

            if (!response.IsSuccessStatusCode)
            {
                StatusLabel.Text = response.StatusCode switch
                {
                    HttpStatusCode.BadRequest => "Vérifie le format de ton adresse e-mail.",
                    HttpStatusCode.Unauthorized => "Connexion refusée. Vérifie tes identifiants et la confirmation de ton compte.",
                    HttpStatusCode.Forbidden => "Accès mobile refusé. Vérifie ton rôle ou l’authentification à deux facteurs.",
                    _ => $"L’API a renvoyé une erreur ({(int)response.StatusCode})."
                };
                return;
            }

            var session = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (string.IsNullOrWhiteSpace(session?.AccessToken))
            {
                StatusLabel.Text = "L’API a répondu sans jeton de connexion.";
                return;
            }
// Bij een nieuwe sessie vervalt de verwijzing naar het vorige offline account.
SecureStorage.Default.Remove("offline_account");

            // Bewaart het toegangstoken voor de volgende aanvraag naar de kleding-API.
            await SecureStorage.Default.SetAsync("access_token", session.AccessToken);
            PasswordEntry.Text = string.Empty;
            StatusLabel.Text = "Connexion réussie. Chargement du dressing…";

try
{
    // Het toegangstoken identificeert de gebruiker bij deze aanvraag.
    using var request = new HttpRequestMessage(HttpMethod.Get, "api/clothing");
    request.Headers.Authorization =
        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", session.AccessToken);

    using var wardrobeResponse = await Api.SendAsync(request);
    if (!wardrobeResponse.IsSuccessStatusCode)
    {
        StatusLabel.Text = $"Connexion réussie. Dressing indisponible (HTTP {(int)wardrobeResponse.StatusCode}).";
        return;
    }

    // De gedeelde DTO zet de JSON-gegevens om in kledingstukken.
    var kledingstukken = await wardrobeResponse.Content.ReadFromJsonAsync<List<ClothingDto>>();

    if (kledingstukken is null)
{
    StatusLabel.Text = "Connexion réussie. Réponse du dressing illisible.";
    return;
}

StatusLabel.Text = string.Empty;
try
{
    await WardrobeCache.SaveAsync(email, kledingstukken);
// Onthoud het account pas nadat de lokale kopie succesvol is opgeslagen.
await SecureStorage.Default.SetAsync("offline_account", email.Trim().ToUpperInvariant());
}
catch (Exception cacheError)
{
    // De online kledinglijst blijft beschikbaar als lokaal opslaan mislukt.
    System.Diagnostics.Debug.WriteLine(
        $"Opslaan van de kledingkast mislukt: {cacheError.GetType().Name}");

    await DisplayAlertAsync(
        "Mode hors ligne",
        "Ton dressing est chargé, mais la sauvegarde sur cet appareil a échoué.",
        "OK");
}
await Navigation.PushAsync(new WardrobePage(kledingstukken, Api, session.AccessToken, email));
}
catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
{
    System.Diagnostics.Debug.WriteLine($"Laden van de kledingkast mislukt: {ex.GetType().Name}");
    StatusLabel.Text = "Connexion réussie. Impossible de charger le dressing.";
}
        }
        catch (HttpRequestException)
        {
            StatusLabel.Text = "Impossible de joindre l’API. Vérifie que le site tourne sur https://localhost:7001.";
        }
        catch (OperationCanceledException)
        {
            StatusLabel.Text = "L’API met trop de temps à répondre. Réessaie.";
        }
        catch (JsonException)
        {
            StatusLabel.Text = "La réponse de connexion est illisible.";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Aanmeldfout: {ex.GetType().Name}");
            StatusLabel.Text = "La connexion n’a pas pu être finalisée sur cet appareil.";
        }
        finally
        {
            LoginButton.IsEnabled = true;
        }
    }
private async void OnOfflineClicked(object? sender, EventArgs e)
{
    if (!LoginButton.IsEnabled)
        return;

    OfflineButton.IsEnabled = false;
    LoginButton.IsEnabled = false;

    try
    {
        // Gebruik het laatst aangemelde account op dit apparaat.
        var account = await SecureStorage.Default.GetAsync("offline_account");
        if (string.IsNullOrWhiteSpace(account))
        {
            StatusLabel.Text = "Connecte-toi une première fois en ligne pour enregistrer ton dressing.";
            return;
        }

        var kledingstukken = await WardrobeCache.LoadAsync(account);
        if (kledingstukken is null)
        {
            StatusLabel.Text = "Aucun dressing sauvegardé pour ce compte.";
            return;
        }

        StatusLabel.Text = string.Empty;
       await Navigation.PushAsync(new WardrobePage(kledingstukken, account)
{
    Title = "Mon dressing · Hors ligne"
});
    }
    catch (Exception ex)
    {
        System.Diagnostics.Debug.WriteLine($"Offline lezen mislukt: {ex.GetType().Name}");
        StatusLabel.Text = "Impossible d’ouvrir la sauvegarde sur cet appareil.";
    }
    finally
    {
        OfflineButton.IsEnabled = true;
        LoginButton.IsEnabled = true;
    }
}

    private sealed record LoginResponse(string AccessToken);
}