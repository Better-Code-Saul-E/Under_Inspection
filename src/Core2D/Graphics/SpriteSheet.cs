using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.Graphics;

public sealed class SpriteSheet
{
    private readonly Dictionary<string, Rectangle> _regions;

    public Texture2D Texture { get; }

    private SpriteSheet(Texture2D texture, Dictionary<string, Rectangle> regions)
    {
        Texture = texture;
        _regions = regions;
    }

    public static SpriteSheet FromRegions(
        Texture2D texture, IEnumerable<KeyValuePair<string, Rectangle>> regions)
    {
        ArgumentNullException.ThrowIfNull(texture);
        ArgumentNullException.ThrowIfNull(regions);

        var copy = new Dictionary<string, Rectangle>(StringComparer.Ordinal);
        foreach (KeyValuePair<string, Rectangle> region in regions)
        {
            if (string.IsNullOrWhiteSpace(region.Key))
            {
                throw new ArgumentException("Every region needs a name.", nameof(regions));
            }

            if (!Sprite.IsSourceRectInBounds(texture, region.Value))
            {
                throw new ArgumentException($"Region '{region.Key}' must fit inside the texture.", nameof(regions));
            }

            if (!copy.TryAdd(region.Key, region.Value))
            {
                throw new ArgumentException($"Region '{region.Key}' is listed twice.", nameof(regions));
            }
        }

        return new SpriteSheet(texture, copy);
    }

    public Rectangle Get(string name)
    {
        return _regions[name];
    }

    public bool TryGet(string name, out Rectangle region)
    {
        return _regions.TryGetValue(name, out region);
    }
}
