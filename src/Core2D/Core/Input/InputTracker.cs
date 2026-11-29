using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Core2D.Core.Input;

public sealed class InputTracker
{
    private readonly Func<Point, Vector2>? _pointerTransform;
    private KeyboardState _previousKeyboard;
    private MouseState _previousMouse;
    private bool _hasPreviousSample;



    public InputTracker(Func<Point, Vector2>? pointerTransform = null)
    {
        _pointerTransform = pointerTransform;
    }



    public InputSnapshot Capture(KeyboardState keyboard, MouseState mouse)
    {
        Point mousePosition = new(mouse.X, mouse.Y);
        Vector2 pointerPosition = _pointerTransform is null
            ? new Vector2(mousePosition.X, mousePosition.Y)
            : _pointerTransform(mousePosition);

        KeyboardState previousKeyboard = _hasPreviousSample
            ? _previousKeyboard
            : keyboard;

        MouseState previousMouse = _hasPreviousSample
            ? _previousMouse
            : mouse;

        var snapshot = new InputSnapshot(
            previousKeyboard,
            keyboard,
            previousMouse,
            mouse,
            pointerPosition);

        _previousKeyboard = keyboard;
        _previousMouse = mouse;
        _hasPreviousSample = true;

        return snapshot;
    }

    public void Reset()
    {
        _hasPreviousSample = false;
    }
}