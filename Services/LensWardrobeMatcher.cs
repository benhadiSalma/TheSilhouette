using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace TheSilhouette.Services;

// Een kledingstuk uit de eigen kledingkast (enkel de nodige velden).
public sealed record WardrobePiece(int Id, string Name, string Color, string Category, bool HasPhoto);

// Een kledingstuk dat de AI op de inspiratiefoto herkende.
public sealed record WardrobeReference(string? Name, string? Color, string? SearchQuery);

// Een kandidaat uit de kledingkast; Similar = zelfde type én zelfde kleur.
public sealed record WardrobeCandidate(WardrobePiece Piece, bool Similar);

// Resultaat per herkend kledingstuk: status ("similar", "alternative",
// "missing" of "unknown") en maximaal vier kandidaten.
public sealed record WardrobeComparison(int Index, string Status, IReadOnlyList<WardrobeCandidate> Candidates);

// Zelfontwikkeld matchingalgoritme (zie projectvoorstel 5.3).
// Lokale, uitlegbare vergelijking op basis van kledingtype en kleur.
// Geen externe API, beeldanalyse of kanspercentage.
public static class LensWardrobeMatcher
{
    // Een kledingtype (bv. "jeans") met zijn groep (bv. "trousers")
    // en de woorden in NL, FR en EN waaraan het herkend wordt.
    private sealed record Kind(string Id, string Group, string[] Words);

    // Hulpfunctie om de tabel hieronder compact te noteren ("woord1|woord2|...").
    private static Kind K(string id, string group, string words) =>
        new(id, group, words.Split('|'));

    // Woordenlijst van kledingtypes. Volgorde: specifiekere types eerst.
    private static readonly Kind[] Kinds = [
        K("tshirt", "tops", "t shirt|tshirt|tee shirt|tee|t-shirts|t shirts"),
        K("blouse", "tops", "blouse|blouses|chemise|chemises|shirt|shirts|hemd|hemden|overhemd|overhemden"),
        K("top", "tops", "tank top|crop top|halter top|top|tops|debardeur|singlet|hemdje"),
        K("jeans", "trousers", "jeans|jean|denim trousers|spijkerbroek|spijkerbroeken"),
        K("shorts", "trousers", "short|shorts|korte broek|bermuda"),
        K("trousers", "trousers", "pants|trousers|pantalon|pantalons|broek|broeken|legging|leggings"),
        K("dress", "dresses", "dress|dresses|robe|robes|jurk|jurken"),
        K("skirt", "skirts", "skirt|skirts|jupe|jupes|rok|rokken"),
        K("blazer", "outerwear", "blazer|blazers|colbert|colberts|suit jacket|veste de costume"),
        K("coat", "outerwear", "trench coat|trenchcoat|trench|overcoat|coat|coats|manteau|manteaux|mantel|mantels|winterjas|winterjassen"),
        K("jacket", "outerwear", "jacket|jackets|veste|vestes|jas|jassen|jack|bomber|perfecto"),
        K("hoodie", "knits", "hoodie|hoodies|sweat a capuche|capuchontrui"),
        K("cardigan", "knits", "cardigan|cardigans|gilet|gilets|vest|vesten"),
        K("sweater", "knits", "sweater|sweaters|jumper|pullover|pull|pulls|trui|truien|sweatshirt|sweat"),
        K("sneakers", "shoes", "sneaker|sneakers|trainers|baskets|sportschoenen"),
        K("boots", "shoes", "boot|boots|bottes|bottines|laars|laarzen|enkellaars"),
        K("heels", "shoes", "heels|pumps|escarpins|hak|hakken|talons"),
        K("sandals", "shoes", "sandal|sandals|sandale|sandales|sandaal|sandalen"),
        K("loafers", "shoes", "loafer|loafers|mocassin|mocassins|instapper"),
        K("shoes", "shoes", "shoe|shoes|chaussure|chaussures|schoen|schoenen"),
        K("bag", "bags", "handbag|handbags|shoulder bag|crossbody bag|tote bag|bag|bags|sac|sacs|tas|tassen|handtas|schoudertas"),
        K("belt", "accessories", "belt|belts|ceinture|ceintures|riem|riemen"),
        K("scarf", "accessories", "scarf|scarves|foulard|echarpe|sjaal|sjaals"),
        K("jewelry", "accessories", "necklace|earrings|bracelet|jewelry|jewellery|collier|bijoux|ketting|oorbellen|armband"),
        K("glasses", "accessories", "sunglasses|glasses|lunettes|zonnebril|bril"),
        K("hat", "headwear", "hat|cap|beanie|chapeau|casquette|bonnet|hoed|pet|muts"),
        K("suit", "formal", "suit|costume|kostuum|pak"),
        K("sportswear", "sports", "sportswear|activewear|sportkleding|vetement de sport")
    ];
    // Woordenlijst van kleuren in NL, FR en EN.
    private static readonly (string Id, string[] Words)[] Colors = [
        ("black", "black|noir|noire|zwart|zwarte".Split('|')),
        ("white", "white|blanc|blanche|wit|witte".Split('|')),
        ("cream", "cream|ivory|creme|ivoire|roomwit|ivoor|ecru|off white".Split('|')),
        ("beige", "beige|sand|zand|sable|taupe".Split('|')),
        ("burgundy", "burgundy|bordeaux|wine red|bordeauxrood|rouge bordeaux|maroon".Split('|')),
        ("red", "red|rouge|rood|rode".Split('|')),
        ("navy", "navy|marine|bleu marine|navy blue|donkerblauw".Split('|')),
        ("blue", "blue|bleu|bleue|blauw|blauwe".Split('|')),
        ("olive", "olive|khaki|kaki|olijf|olijfgroen".Split('|')),
        ("green", "green|vert|verte|groen|groene".Split('|')),
        ("pink", "pink|rose|roze".Split('|')),
        ("purple", "purple|violet|violette|paars|paarse|lilac|lilas".Split('|')),
        ("brown", "brown|bruin|bruine|marron|brun|brune|camel".Split('|')),
        ("gray", "gray|grey|gris|grise|grijs|grijze".Split('|')),
        ("yellow", "yellow|jaune|geel|gele".Split('|')),
        ("orange", "orange|oranje".Split('|')),
        ("gold", "gold|goud|dore|doree".Split('|')),
        ("silver", "silver|zilver|argente|argentee".Split('|'))
    ];
    // Maakt een tekst vergelijkbaar: accenten weg, kleine letters,
    // leestekens vervangen door spaties en een spatie vooraan en achteraan.
    // Voorbeeld: "Blazer Beige-Crème" wordt " blazer beige creme ".
    private static string Normalize(string? value)
    {
        var text = (value ?? "").Normalize(NormalizationForm.FormD);

        var plain = new string(text
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray())
            .ToLowerInvariant();

        return " " + Regex.Replace(plain, @"[^\p{L}\p{N}]+", " ").Trim() + " ";
    }

    // Controleert of een volledig woord in de genormaliseerde tekst voorkomt.
    private static bool Has(string normalized, string word) =>
        normalized.Contains(" " + word + " ", StringComparison.Ordinal);

    // Zoekt het kledingtype dat in een tekst vermeld wordt.
    private static Kind? FindKind(string? value)
    {
        var s = Normalize(value);

        // Langere termen eerst, zodat bijvoorbeeld 'suit jacket' niet als pak telt.
        return Kinds
            .SelectMany(k => k.Words.Select(w => (Kind: k, Word: w)))
            .Where(x => Has(s, x.Word))
            .OrderByDescending(x => x.Word.Length)
            .Select(x => x.Kind)
            .FirstOrDefault();
    }

    // Zoekt alle kleuren die in een tekst vermeld worden.
    private static HashSet<string> FindColors(string? value)
    {
        var s = Normalize(value);
        var result = new HashSet<string>();

        foreach (var (id, words) in Colors)
        {
            if (words.Any(w => Has(s, w)))
            {
                result.Add(id);
            }
        }

        // Een specifieke tint heeft voorrang op het algemenere kleurwoord.
        if (result.Contains("navy")) result.Remove("blue");
        if (result.Contains("burgundy")) result.Remove("red");
        if (result.Contains("olive")) result.Remove("green");
        if (result.Contains("cream")) result.Remove("white");
        return result;
    }
    // Koppelt een categorie uit de databank aan een groep van kledingtypes.
    private static string? CategoryGroup(string? value) => Normalize(value).Trim() switch
    {
        "tops" => "tops", "broeken" => "trousers", "jurken" => "dresses", "rokken" => "skirts",
        "jassen" => "outerwear", "truien" => "knits", "schoenen" => "shoes", "tassen" => "bags",
        "accessoires" => "accessories", "sportkleding" => "sports", "formele kleding" => "formal", "hoofddeksels" => "headwear",
        _ => FindKind(value)?.Group
    };
    // Vergelijkt één herkend kledingstuk met de volledige kledingkast.
    // Score (rank): 3 = zelfde type en kleur, 2 = zelfde type,
    // 1 = zelfde groep (bv. een andere broek).
    public static WardrobeComparison Compare(
        int index,
        WardrobeReference reference,
        IReadOnlyList<WardrobePiece> wardrobe)
    {
        // De Engelse zoekterm van Gemini helpt ook wanneer de naam in een andere taal staat.
        var kind = FindKind(reference.SearchQuery) ?? FindKind(reference.Name);
        var colors = FindColors(reference.Color);

        // Onbekend type: geen vergelijking mogelijk.
        if (kind is null)
        {
            return new(index, "unknown", []);
        }

        var matches = new List<(WardrobeCandidate Candidate, int Rank)>();

        foreach (var item in wardrobe)
        {
            // Type van het eigen kledingstuk, anders de groep van de categorie.
            var ownKind = FindKind(item.Name);
            var group = ownKind?.Group ?? CategoryGroup(item.Category);

            // Enkel kledingstukken uit dezelfde groep komen in aanmerking.
            if (group != kind.Group)
            {
                continue;
            }

            var ownColors = FindColors(item.Color);
            var sameColor = colors.Count > 0 && colors.Overlaps(ownColors);
            var sameType = ownKind?.Id == kind.Id;
            var similar = sameType && sameColor;
            var rank = similar ? 3 : sameType ? 2 : 1;

            matches.Add((new(item, similar), rank));
        }

        // De vier beste kandidaten, gesorteerd op score.
        var candidates = matches
            .OrderByDescending(x => x.Rank)
            .ThenBy(x => x.Candidate.Piece.Id)
            .Take(4)
            .Select(x => x.Candidate)
            .ToArray();

        // Status: gelijkaardig stuk gevonden, enkel alternatieven, of ontbrekend.
        string status = candidates.Any(c => c.Similar)
            ? "similar"
            : candidates.Length > 0 ? "alternative" : "missing";

        return new(index, status, candidates);
    }
}
