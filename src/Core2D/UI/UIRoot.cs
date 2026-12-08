using System;
using System.Collections.Generic;
using Core2D.Core.Input;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.UI;

public sealed class UIRoot
{
    private readonly List<UIElement> _elements = new List<UIElement>();
    private UIButton? _hoveredButton;
    private UIButton? _capturedButton;
    private bool _isRouting;

    public bool Add(UIElement element)
    {
        if (_isRouting)
        {
            return false;
        }

        ArgumentNullException.ThrowIfNull(element);
        if (element.Parent is not null || element.RootOwner is not null)
        {
            throw new InvalidOperationException("The element already belongs to a panel or root.");
        }

        _elements.Add(element);
        element.RootOwner = this;
        return true;
    }

    public bool Remove(UIElement element)
    {
        if (_isRouting)
        {
            return false;
        }

        ArgumentNullException.ThrowIfNull(element);

        for (int index = 0; index < _elements.Count; index++)
        {
            if (_elements[index] == element)
            {
                _elements.RemoveAt(index);
                element.RootOwner = null;
                ClearInvalidTargets();
                return true;
            }
        }

        return false;
    }

    public UIButton? Update(InputSnapshot input)
    {
        if (_isRouting)
        {
            return null;
        }

        _isRouting = true;

        try
        {
            ClearInvalidTargets();

            UIButton? hit = FindTopButton(input.PointerPosition);
            SetHovered(hit);

            if (input.IsLeftJustPressed)
            {
                SetCaptured(hit);
            }

            if (!input.IsLeftJustReleased)
            {
                return null;
            }

            UIButton? captured = _capturedButton;
            SetCaptured(null);

            // A matching hit is still attached, visible, and enabled.
            return captured == hit ? captured : null;
        }
        finally
        {
            _isRouting = false;
        }
    }

    public void CancelInteraction()
    {
        SetHovered(null);
        SetCaptured(null);
    }

    public void Draw(SpriteBatch batch, UIStyle style)
    {
        foreach (UIElement element in _elements)
        {
            element.Draw(batch, style);
        }
    }

    private UIButton? FindTopButton(Vector2 point)
    {
        for (int index = _elements.Count - 1; index >= 0; index--)
        {
            if (TryHit(_elements[index], point, out UIButton? button))
            {
                return button;
            }
        }

        return null;
    }

    // True consumes the hit. A null button then means the hit was blocked.
    private static bool TryHit(UIElement element, Vector2 point, out UIButton? button)
    {
        button = null;

        if (!element.IsVisible)
        {
            return false;
        }

        if (element is Panel panel)
        {
            for (int index = panel.Children.Count - 1; index >= 0; index--)
            {
                if (TryHit(panel.Children[index], point, out button))
                {
                    return true;
                }
            }

            return panel.BlocksPointer && panel.Bounds.Contains(point);
        }

        if (element is not UIButton candidate || !candidate.Bounds.Contains(point))
        {
            return false;
        }

        if (candidate.IsEffectivelyEnabled)
        {
            button = candidate;
        }

        return true;
    }

    private void ClearInvalidTargets()
    {
        if (_hoveredButton is UIButton hovered && !CanInteract(hovered))
        {
            SetHovered(null);
        }

        if (_capturedButton is UIButton captured && !CanInteract(captured))
        {
            SetCaptured(null);
        }
    }

    private bool CanInteract(UIButton button)
    {
        if (!button.IsEffectivelyVisible || !button.IsEffectivelyEnabled)
        {
            return false;
        }

        UIElement topLevel = button;
        while (topLevel.Parent is UIElement parent)
        {
            topLevel = parent;
        }

        return topLevel.RootOwner == this;
    }

    private void SetHovered(UIButton? button)
    {
        if (_hoveredButton == button)
        {
            return;
        }

        _hoveredButton?.SetHovered(false);
        _hoveredButton = button;
        _hoveredButton?.SetHovered(true);
    }

    private void SetCaptured(UIButton? button)
    {
        if (_capturedButton == button)
        {
            return;
        }

        _capturedButton?.SetPressed(false);
        _capturedButton = button;
        _capturedButton?.SetPressed(true);
    }
}
