using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.Graphics;

public sealed class Sprite
{
    private Rectangle? _sourceRect;

    public Texture2D Texture { get; }
    public Color Tint { get; set; } = Color.White;
    public Vector2 Scale { get; set; } = Vector2.One;
    public float Rotation { get; set; }
    public SpriteEffects Effects { get; set; }

    // The anchor is relative to the source image. Zero is the top-left corner.
    public Vector2 Anchor { get; set; }

    public Rectangle? SourceRect
    {
        get => _sourceRect;
        set
        {
            if (value is Rectangle source && !IsSourceRectInBounds(Texture, source))
            {
                throw new ArgumentOutOfRangeException(nameof(value), "The source rectangle must fit inside the texture.");
            }

            _sourceRect = value;
        }
    }

    public Sprite(Texture2D texture, Rectangle? sourceRect = null)
    {
        ArgumentNullException.ThrowIfNull(texture);
        Texture = texture;
        SourceRect = sourceRect;
    }

    public void Draw(SpriteBatch batch, Vector2 anchorPosition)
    {
        Vector2 sourceSize = GetSourceSize();
        DrawAt(batch, anchorPosition, sourceSize, Scale);
    }

    // The destination gives the sprite's size and position before rotation.
    public void Draw(SpriteBatch batch, Rectangle destination)
    {
        Vector2 sourceSize = GetSourceSize();
        var destinationSize = new Vector2(destination.Width, destination.Height);
        var topLeft = new Vector2(destination.X, destination.Y);
        Vector2 anchorPosition = topLeft + destinationSize * Anchor;

        DrawAt(batch, anchorPosition, sourceSize, destinationSize / sourceSize);
    }

    internal static bool IsSourceRectInBounds(Texture2D texture, Rectangle source)
    {
        return source.X >= 0
            && source.Y >= 0
            && source.Width > 0
            && source.Height > 0
            && source.X <= texture.Width - source.Width
            && source.Y <= texture.Height - source.Height;
    }

    private Vector2 GetSourceSize()
    {
        return SourceRect is Rectangle source
            ? new Vector2(source.Width, source.Height)
            : new Vector2(Texture.Width, Texture.Height);
    }

    private void DrawAt(SpriteBatch batch, Vector2 position, Vector2 sourceSize, Vector2 scale)
    {
        Vector2 origin = sourceSize * Anchor;
        batch.Draw(Texture, position, SourceRect, Tint, Rotation, origin, scale, Effects, 0f);
    }
}
