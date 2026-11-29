using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.UI;

public sealed class UIStyle
{
    public SpriteFont Font { get; }
    public Texture2D Pixel { get; }

    public Color TextColor { get; set; }
    public Color PanelColor { get; set; }
    public Color ButtonColor { get; set; }

    // Opacity is a fraction from 0 (transparent) to 1 (opaque).
    public float ButtonOpacity { get; set; } = 0.85f;
    public float ButtonHoverOpacity { get; set; } = 1f;
    public float ButtonPressedOpacity { get; set; } = 0.70f;
    public float ButtonDisabledOpacity { get; set; } = 0.45f;
    public float DisabledTextOpacity { get; set; } = 0.60f;

    public UIStyle(
        SpriteFont font,
        Texture2D pixel,
        Color textColor,
        Color panelColor,
        Color buttonColor)
    {
        Font = font ?? throw new ArgumentNullException(nameof(font));
        Pixel = pixel ?? throw new ArgumentNullException(nameof(pixel));
        TextColor = textColor;
        PanelColor = panelColor;
        ButtonColor = buttonColor;
    }

    internal Color GetTextColor(bool isEnabled, Color? tint = null)
    {
        Color color = tint ?? TextColor;
        return isEnabled ? color : Color.Multiply(color, DisabledTextOpacity);
    }
}
