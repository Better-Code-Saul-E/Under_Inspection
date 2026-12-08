using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Under_Inspection.Models.Entrants;

public sealed class AppearanceGenerator
{
    private const int SkinPaletteSize = 7;
    private const int HairPaletteSize = 8;
    private const int FabricPaletteSize = 8;

    private const int SkinSourceSlot = 0;
    private const int HairSourceSlot = 6;
    private const int FabricSourceSlot = 5;

    private static readonly int[] BackHairStyles = { 11, 12, 14, 15, 16, 19, 21, 22 };

    private static readonly Color[] TintPalette =
    {
        new Color(251, 101, 148),
        new Color(252, 163, 91),
        new Color(252, 216, 90),
        new Color(115, 222, 123),
        new Color(89, 196, 246),
        new Color(181, 130, 247)
    };

    private readonly Random _random;

    public AppearanceGenerator(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        _random = random;
    }

    public AppearanceRecipe Generate()
    {
        int hairStyleIndex = _random.Next(23);
        int hairNumber = hairStyleIndex * HairPaletteSize + HairSourceSlot + 1;
        Color hairTint = PickTint();

        var layers = new List<AppearanceLayer>(11);

        if (Array.IndexOf(BackHairStyles, hairStyleIndex) >= 0)
        {
            layers.Add(new AppearanceLayer(
                $"character_parts/hair/hair_{hairNumber:D3}_back", hairTint));
        }

        layers.Add(PickPart("body", "body", 6, 1, 0));
        layers.Add(PickPart("necks", "neck", 6, SkinPaletteSize, SkinSourceSlot));
        layers.Add(PickPart("clothes", "clothes", 16, FabricPaletteSize, FabricSourceSlot));
        layers.Add(PickPart("ears", "ear", 6, SkinPaletteSize, SkinSourceSlot));
        layers.Add(PickPart("head", "head", 12, SkinPaletteSize, SkinSourceSlot));
        layers.Add(PickPart("eyes", "eye", 17, SkinPaletteSize, SkinSourceSlot));
        layers.Add(PickPart("brows", "brow", 10, HairPaletteSize, HairSourceSlot));
        layers.Add(PickPart("nose", "nose", 11, SkinPaletteSize, SkinSourceSlot));
        layers.Add(PickPart("mouth", "mouth", 15, SkinPaletteSize, SkinSourceSlot));
        layers.Add(new AppearanceLayer(
            $"character_parts/hair/hair_{hairNumber:D3}_front", hairTint));

        return new AppearanceRecipe(layers);
    }

    private AppearanceLayer PickPart(
        string folder, string prefix, int styleCount, int paletteSize, int sourceSlot)
    {
        int styleIndex = _random.Next(styleCount);
        int fileNumber = styleIndex * paletteSize + sourceSlot + 1;
        string assetKey = $"character_parts/{folder}/{prefix}_{fileNumber:D3}";

        return new AppearanceLayer(assetKey, PickTint());
    }

    private Color PickTint()
    {
        return TintPalette[_random.Next(TintPalette.Length)];
    }
}