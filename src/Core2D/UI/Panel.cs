using System;
using System.Collections.Generic;
using Core2D.Core.Geometry;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.UI;

public sealed class Panel : UIElement
{
    public IReadOnlyList<UIElement> Children { get; }
    public Color? FillColor { get; set; }
    public bool BlocksPointer { get; set; } = true;



    public Panel(FloatRect bounds, IEnumerable<UIElement> children, Color? fillColor = null) : base(bounds)
    {
        ArgumentNullException.ThrowIfNull(children);
        var copy = new List<UIElement>(children);

        // Validate every child before claiming ownership of any of them.
        for (int index = 0; index < copy.Count; index++)
        {
            UIElement child = copy[index];
            ArgumentNullException.ThrowIfNull(child);

            if (child.Parent is not null || child.RootOwner is not null)
            {
                throw new InvalidOperationException("The child already belongs to a panel or root.");
            }

            for (int previousIndex = 0; previousIndex < index; previousIndex++)
            {
                if (copy[previousIndex] == child)
                {
                    throw new InvalidOperationException("A panel can contain each child instance only once.");
                }
            }
        }

        Children = copy.AsReadOnly();
        FillColor = fillColor;

        foreach (UIElement child in Children)
        {
            child.Parent = this;
        }
    }

    protected override void OnDraw(SpriteBatch batch, UIStyle style)
    {
        DrawFill(batch, style.Pixel, FillColor ?? style.PanelColor);

        foreach (UIElement child in Children)
        {
            child.Draw(batch, style);
        }
    }
}
