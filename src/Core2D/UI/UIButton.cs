using System;
using Core2D.Core.Geometry;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.UI;

public sealed class UIButton : UIElement
{
    private string? _measuredText;
    private SpriteFont? _measuredFont;
    private Vector2 _measuredSize;

    public string Text { get; set; }
    public Color? FillColor { get; }
    public bool IsHovered { get; private set; }
    public bool IsPressed { get; private set; }



    public UIButton(FloatRect bounds, string text, Color? fillColor = null) : base(bounds)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
        FillColor = fillColor;
    }



    internal void SetHovered(bool hovered)
    {
        IsHovered = hovered;
    }

    internal void SetPressed(bool pressed)
    {
        IsPressed = pressed;
    }

    protected override void OnDraw(SpriteBatch batch, UIStyle style)
    {
        bool enabled = IsEffectivelyEnabled;
        float opacity = GetFillOpacity(style, enabled);

        Color fillColor = FillColor ?? style.ButtonColor;
        DrawFill(batch, style.Pixel, Color.Multiply(fillColor, opacity));

        if (_measuredText != Text || _measuredFont != style.Font)
        {
            _measuredSize = style.Font.MeasureString(Text);
            _measuredText = Text;
            _measuredFont = style.Font;
        }

        Vector2 textPosition = Bounds.Center - _measuredSize * 0.5f;
        batch.DrawString(style.Font, Text, textPosition, style.GetTextColor(enabled));
    }

    private float GetFillOpacity(UIStyle style, bool enabled)
    {
        if (!enabled)
        {
            return style.ButtonDisabledOpacity;
        }

        if (IsPressed)
        {
            return style.ButtonPressedOpacity;
        }

        return IsHovered ? style.ButtonHoverOpacity : style.ButtonOpacity;
    }
}
