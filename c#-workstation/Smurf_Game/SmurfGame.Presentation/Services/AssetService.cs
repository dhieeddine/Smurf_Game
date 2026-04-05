namespace SmurfGame.Presentation.Services;

public class AssetService : IAssetService
{
    private const string Fallback = "pack://application:,,,/Assets/smurf/front.png";

    private readonly Dictionary<string, string> _assets = new(StringComparer.OrdinalIgnoreCase)
    {
        ["background"] = "pack://application:,,,/Assets/background/background.png",
        ["backgroundHome"] = "pack://application:,,,/Assets/background/background.png",
        ["smurf"] = "pack://application:,,,/Assets/smurf/front.png",
        ["smurfFront"] = "pack://application:,,,/Assets/smurf/front.png",
        ["smurfBack"] = "pack://application:,,,/Assets/smurf/back.png",
        ["smurfLeft"] = "pack://application:,,,/Assets/smurf/left.png",
        ["smurfRight"] = "pack://application:,,,/Assets/smurf/right.png",
        ["grandSmurf"] = "pack://application:,,,/Assets/smurf/back.png",
        ["spider"] = "pack://application:,,,/Assets/eneme/spider.png",
        ["bzzfly"] = "pack://application:,,,/Assets/eneme/buzzfly.png",
        ["obstacle"] = "pack://application:,,,/Assets/obstacles/obstacle.png",
        ["berry"] = "pack://application:,,,/Assets/potions/berry.png",
        ["redPotion"] = "pack://application:,,,/Assets/potions/red_potion.png",
        ["bluePotion"] = "pack://application:,,,/Assets/potions/blue_potion.png"
    };

    public string Resolve(string assetKey)
    {
        if (string.IsNullOrWhiteSpace(assetKey))
        {
            return Fallback;
        }

        return _assets.TryGetValue(assetKey, out var value) ? value : Fallback;
    }
}
