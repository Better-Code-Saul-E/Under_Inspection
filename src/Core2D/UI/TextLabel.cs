using System;
using Core2D.Core.Geometry;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.UI;

public sealed class TextLabel : UIElement
{
    public string Text { get; set; }
    public Color? Tint { get; set; }
    public TextAlignment Alignment { get; }

    public TextLabel(FloatRect bounds, string text, Color? tint = null, TextAlignment alignment = TextAlignment.Left)
        : base(bounds)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));

        Tint = tint;
        Alignment = alignment;
    }

    protected override void OnDraw(SpriteBatch batch, UIStyle style)
    {
        FloatRect bounds = Bounds;
        Vector2 position = bounds.Position;

        if (Alignment != TextAlignment.Left)
        {
            float textWidth = style.Font.MeasureString(Text).X;

            position.X = Alignment switch
            {
                TextAlignment.Center => bounds.Center.X - textWidth / 2f,
                TextAlignment.Right => bounds.Right - textWidth,
                _ => bounds.Left
            };
        }

        Color color = style.GetTextColor(IsEffectivelyEnabled, Tint);
        batch.DrawString(style.Font, Text, position, color);
    }
}
