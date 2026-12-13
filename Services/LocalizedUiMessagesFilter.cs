using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Localization;

namespace TheSilhouette.Services;

// Vertaalt uitsluitend bekende meldingen voor HTML-pagina's.
public sealed class LocalizedUiMessagesFilter(
    IStringLocalizer<SharedResource> localizer,
    ITempDataDictionaryFactory tempDataFactory) : IAsyncResultFilter
{
    private static readonly Dictionary<string, string> MessageKeys = new(StringComparer.Ordinal)
    {
            ["Ongeldige inloggegevens."] = "InvalidLogin",
            ["Ongeldige aanmeldgegevens."] = "InvalidLogin",
            ["Ongeldige loginpoging."] = "InvalidLogin",
            ["Ongeldige aanmeldpoging."] = "InvalidLogin",
            ["Invalid login attempt."] = "InvalidLogin",
            ["Je account is geblokkeerd."] = "AccountBlocked",
            ["Dit account is geblokkeerd."] = "AccountBlocked",
            ["Je account heeft geen toegang."] = "AccountNotAllowed",
            ["Bevestig eerst je e-mailadres."] = "AccountNotAllowed",
            ["Je profiel werd bijgewerkt."] = "ProfileSaved",
            ["Je profiel werd succesvol bijgewerkt."] = "ProfileSaved",
            ["Je profiel is bijgewerkt."] = "ProfileSaved",
            ["Je profiel is succesvol bijgewerkt."] = "ProfileSaved",
            ["Selecteer minstens één kledingstuk."] = "SelectAtLeastOne",
            ["Een geselecteerd kledingstuk is niet beschikbaar."] = "ClothingUnavailable",
            ["De outfit werd toegevoegd."] = "OutfitCreated",
            ["De outfit werd gewijzigd."] = "OutfitUpdated",
            ["De outfit werd verwijderd."] = "OutfitDeleted",
            ["De outfit kon niet worden opgeslagen."] = "OutfitSaveError",
            ["De outfit kon niet worden verwijderd."] = "OutfitDeleteError",
            ["Het kledingstuk werd toegevoegd."] = "ClothingCreated",
            ["Het kledingstuk werd gewijzigd."] = "ClothingUpdated",
            ["Het kledingstuk werd verwijderd."] = "ClothingDeleted",
            ["Het kledingstuk kon niet worden opgeslagen."] = "ClothingSaveError",
            ["Het kledingstuk kon niet worden verwijderd."] = "ClothingDeleteError",
            ["De categorie werd toegevoegd."] = "CategoryCreated",
            ["De categorie werd gewijzigd."] = "CategoryUpdated",
            ["De categorie werd verwijderd."] = "CategoryDeleted",
            ["De categorie kon niet worden opgeslagen."] = "CategorySaveError",
            ["De categorie kon niet worden verwijderd."] = "CategoryDeleteError",
            ["Selecteer een geldige categorie."] = "CategoryUnavailable",
            ["Deze categorie bestaat al."] = "DuplicateCategory",
            ["De gebruiker werd geblokkeerd."] = "UserBlocked",
            ["De gebruiker werd gedeblokkeerd."] = "UserUnblocked",
            ["De rol werd gewijzigd."] = "RoleUpdated",
            ["Outfit toegevoegd aan favorieten."] = "FavoriteAdded",
            ["Outfit verwijderd uit favorieten."] = "FavoriteRemoved",
            ["De favorietenstatus kon niet worden bijgewerkt. Probeer opnieuw."] = "FavoriteError",
    };

    private string Translate(string message)
    {
        if (MessageKeys.TryGetValue(message, out var key))
        {
            var translated = localizer[key];
            return translated.ResourceNotFound ? message : translated.Value;
        }
        return message;
    }

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ViewResult or PartialViewResult or PageResult)
        {
            foreach (var entry in context.ModelState.Values)
            {
                for (int i = 0; i < entry.Errors.Count; i++)
                {
                    var error = entry.Errors[i];
                    if (error.Exception != null) continue;
                    var translated = Translate(error.ErrorMessage);
                    if (translated != error.ErrorMessage)
                        entry.Errors[i] = new Microsoft.AspNetCore.Mvc.ModelBinding.ModelError(translated);
                }
            }
            var tempData = tempDataFactory.GetTempData(context.HttpContext);
            foreach (var key in new[] { "ClothingSuccess", "ClothingError", "OutfitSuccess", "OutfitError", "CategorySuccess", "CategoryError", "UserSuccess", "UserError", "StatusMessage", "EmailError", "WelcomeMessage" })
            {
                if (tempData.Peek(key) is string message)
                {
                    var translated = Translate(message);
                    if (key == "WelcomeMessage")
                    {
                        foreach (var prefix in new[] { "Welkom terug, ", "Welkom, " })
                        {
                            if (message.StartsWith(prefix, StringComparison.Ordinal) && message.EndsWith('!'))
                            {
                                var name = message[prefix.Length..^1];
                                translated = localizer["WelcomeBack", name].Value;
                                break;
                            }
                        }
                    }
                    if (translated != message) tempData[key] = translated;
                }
            }
        }
        await next();
    }
}
