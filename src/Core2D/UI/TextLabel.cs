using System;
using Core2D.Core.Geometry;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.UI;

public sealed class TextLabel : UIElement
{
    public string Text { get; set; }
    public Color? Tint { get; set; }

    public TextLabel(FloatRect bounds, string text)
        : base(bounds)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    protected override void OnDraw(SpriteBatch batch, UIStyle style)
    {
        Color color = style.GetTextColor(IsEffectivelyEnabled, Tint);
        batch.DrawString(style.Font, Text, Bounds.Position, color);
    }
}
