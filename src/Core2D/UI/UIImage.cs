using Core2D.Core.Geometry;
using Core2D.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.UI;

public sealed class UIImage : UIElement
{
    private readonly Sprite _sprite;

    public Texture2D Texture => _sprite.Texture;

    public Rectangle? SourceRect
    {
        get => _sprite.SourceRect;
        set => _sprite.SourceRect = value;
    }

    public Color Tint
    {
        get => _sprite.Tint;
        set => _sprite.Tint = value;
    }



    public UIImage(FloatRect bounds, Texture2D texture, Rectangle? sourceRect = null) : base(bounds)
    {
        _sprite = new Sprite(texture, sourceRect);
    }



    protected override void OnDraw(SpriteBatch batch, UIStyle style)
    {
        var destination = new Rectangle(
            (int)Bounds.Left,
            (int)Bounds.Top,
            (int)Bounds.Width,
            (int)Bounds.Height);

        _sprite.Draw(batch, destination);
    }
}
