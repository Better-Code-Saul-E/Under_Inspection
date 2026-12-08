using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Under_Inspection.Models.Entrants;

namespace Under_Inspection.Graphics;

public sealed class PortraitRenderer : IDisposable
{
    private readonly ContentManager _content;
    private readonly Dictionary<string, Texture2D> _grayscaleTextures = new Dictionary<string, Texture2D>(StringComparer.Ordinal);
    private IReadOnlyList<AppearanceLayer> _layers = Array.Empty<AppearanceLayer>();

    public PortraitRenderer(ContentManager content)
    {
        ArgumentNullException.ThrowIfNull(content);
        _content = content;
    }

    public void SetAppearance(AppearanceRecipe? appearance)
    {
        IReadOnlyList<AppearanceLayer> layers = appearance?.Layers ?? Array.Empty<AppearanceLayer>();

        foreach (AppearanceLayer layer in layers)
        {
            if (_grayscaleTextures.ContainsKey(layer.AssetKey))
            {
                continue;
            }

            Texture2D source = _content.Load<Texture2D>(layer.AssetKey);
            _grayscaleTextures.Add(layer.AssetKey, CreateGrayscaleTexture(source));
        }

        _layers = layers;
    }

    public void Draw(SpriteBatch batch, Rectangle destination)
    {
        foreach (AppearanceLayer layer in _layers)
        {
            batch.Draw(_grayscaleTextures[layer.AssetKey], destination, layer.Tint);
        }
    }

    public void Dispose()
    {
        foreach (Texture2D texture in _grayscaleTextures.Values)
        {
            texture.Dispose();
        }

        _grayscaleTextures.Clear();
        _layers = Array.Empty<AppearanceLayer>();
    }

    private static Texture2D CreateGrayscaleTexture(Texture2D source)
    {
        var pixels = new Color[source.Width * source.Height];
        source.GetData(pixels);

        for (int index = 0; index < pixels.Length; index++)
        {
            Color pixel = pixels[index];
            byte shade = (byte)((pixel.R * 299 + pixel.G * 587 + pixel.B * 114 + 500) / 1000);
            pixels[index] = new Color(shade, shade, shade, pixel.A);
        }

        var grayscale = new Texture2D(
            source.GraphicsDevice, source.Width, source.Height, false, SurfaceFormat.Color);
        try
        {
            grayscale.SetData(pixels);
            return grayscale;
        }
        catch
        {
            grayscale.Dispose();
            throw;
        }
    }
}
