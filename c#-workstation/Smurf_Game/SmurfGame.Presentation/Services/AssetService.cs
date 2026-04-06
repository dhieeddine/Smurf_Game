namespace SmurfGame.Presentation.Services;

public class AssetService : IAssetService
{
    private const string Fallback = "pack://application:,,,/Assets/smurf/smurf/front.png";

    private readonly Dictionary<string, string> _assets = new(StringComparer.OrdinalIgnoreCase)
    {
        ["background"] = "pack://application:,,,/Assets/background/background.png",
        ["background2"] = "pack://application:,,,/Assets/background/background2.png",
        ["backgroundHome"] = "pack://application:,,,/Assets/background/menu_back.png",
        ["menuBack2"] = "pack://application:,,,/Assets/background/menu_back2.png",
        ["menueBack2"] = "pack://application:,,,/Assets/background/menue_back2.png",
        ["smurf"] = "pack://application:,,,/Assets/smurf/smurf/front.png",
        ["smurfFront"] = "pack://application:,,,/Assets/smurf/smurf/front.png",
        ["bigSmurfFront"] = "pack://application:,,,/Assets/smurf/big_smurf/front.png",
        ["smurfBack"] = "pack://application:,,,/Assets/smurf/smurf/back.png",
        ["smurfLeft"] = "pack://application:,,,/Assets/smurf/smurf/left.png",
        ["smurfRight"] = "pack://application:,,,/Assets/smurf/smurf/right.png",
        ["grandSmurf"] = "pack://application:,,,/Assets/smurf/big_smurf/front.png",
        ["grandSmurfFront"] = "pack://application:,,,/Assets/smurf/big_smurf/front.png",
        ["grandSmurfBack"] = "pack://application:,,,/Assets/smurf/big_smurf/back.png",
        ["grandSmurfLeft"] = "pack://application:,,,/Assets/smurf/big_smurf/left.png",
        ["grandSmurfRight"] = "pack://application:,,,/Assets/smurf/big_smurf/right.png",
        ["flag"] = "pack://application:,,,/Assets/drapot/drapot.png",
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
