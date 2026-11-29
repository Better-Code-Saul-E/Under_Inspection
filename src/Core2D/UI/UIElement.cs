using Core2D.Core.Geometry;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.UI;

public abstract class UIElement
{
    public FloatRect Bounds { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool IsEnabled { get; set; } = true;

    internal UIElement? Parent { get; set; }
    internal UIRoot? RootOwner { get; set; }

    internal bool IsEffectivelyVisible =>
        IsVisible && (Parent?.IsEffectivelyVisible ?? true);

    internal bool IsEffectivelyEnabled =>
        IsEnabled && (Parent?.IsEffectivelyEnabled ?? true);

    protected UIElement(FloatRect bounds)
    {
        Bounds = bounds;
    }

    public void Draw(SpriteBatch batch, UIStyle style)
    {
        if (IsEffectivelyVisible)
        {
            OnDraw(batch, style);
        }
    }

    protected abstract void OnDraw(SpriteBatch batch, UIStyle style);

    protected void DrawFill(SpriteBatch batch, Texture2D pixel, Color color)
    {
        var destination = new Rectangle(
            (int)Bounds.Left,
            (int)Bounds.Top,
            (int)Bounds.Width,
            (int)Bounds.Height);

        batch.Draw(pixel, destination, color);
    }
}
