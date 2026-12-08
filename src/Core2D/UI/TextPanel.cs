using System;
using System.Collections.Generic;
using Core2D.Core.Geometry;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.UI;

public sealed class TextPanel : UIElement
{
    private IReadOnlyList<string> _wrappedLines = Array.Empty<string>();
    private string? _wrappedText;
    private float _wrappedWidth;
    private Vector2 _wrappedPadding;
    private SpriteFont? _wrappedFont;

    public string Text { get; set; }
    public Vector2 Padding { get; set; }
    public Color? Tint { get; set; }



    public TextPanel(FloatRect bounds, string text, Color? tint = null) : base(bounds)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
        Tint = tint;
    }



    protected override void OnDraw(SpriteBatch batch, UIStyle style)
    {
        float availableWidth = Bounds.Width - 2f * Padding.X;
        if (!float.IsFinite(availableWidth) || availableWidth <= 0f)
        {
            return;
        }

        EnsureWrapped(style.Font, availableWidth);

        Vector2 position = Bounds.Position + Padding;
        Color color = style.GetTextColor(IsEffectivelyEnabled, Tint);

        foreach (string line in _wrappedLines)
        {
            if (line.Length > 0)
            {
                batch.DrawString(style.Font, line, position, color);
            }

            position.Y += style.Font.LineSpacing;
        }
    }

    private void EnsureWrapped(SpriteFont font, float availableWidth)
    {
        if (_wrappedText == Text && _wrappedWidth == availableWidth &&
            _wrappedPadding == Padding && _wrappedFont == font)
        {
            return;
        }

        _wrappedLines = TextWrapper.Wrap(Text, availableWidth, line => font.MeasureString(line).X);
        _wrappedText = Text;
        _wrappedWidth = availableWidth;
        _wrappedPadding = Padding;
        _wrappedFont = font;
    }
}
