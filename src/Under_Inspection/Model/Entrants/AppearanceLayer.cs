using Microsoft.Xna.Framework;

namespace Under_Inspection.Models.Entrants;

public readonly record struct AppearanceLayer
{
    public string AssetKey { get; }
    public Color Tint { get; }



    public AppearanceLayer(string assetKey, Color tint)
    {
        AssetKey = assetKey;
        Tint = tint;
    }
}