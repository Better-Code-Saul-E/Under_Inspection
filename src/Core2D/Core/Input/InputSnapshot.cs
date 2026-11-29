using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Core2D.Core.Input;

public readonly struct InputSnapshot
{
    private readonly KeyboardState _previousKeyboard;
    private readonly KeyboardState _currentKeyboard;
    private readonly MouseState _previousMouse;
    private readonly MouseState _currentMouse;

    public Vector2 PointerPosition { get; }



    public InputSnapshot(KeyboardState previousKeyboard, KeyboardState currentKeyboard,
        MouseState previousMouse, MouseState currentMouse, Vector2 pointerPosition)
    {
        _previousKeyboard = previousKeyboard;
        _currentKeyboard = currentKeyboard;
        _previousMouse = previousMouse;
        _currentMouse = currentMouse;
        PointerPosition = pointerPosition;
    }



    public bool IsKeyDown(Keys key) => _currentKeyboard.IsKeyDown(key);
    public bool IsKeyJustPressed(Keys key) => _previousKeyboard.IsKeyUp(key) && _currentKeyboard.IsKeyDown(key);
    public bool IsKeyJustReleased(Keys key) => _previousKeyboard.IsKeyDown(key) && _currentKeyboard.IsKeyUp(key);

    public bool IsLeftDown => _currentMouse.LeftButton == ButtonState.Pressed;
    public bool IsLeftJustPressed => _previousMouse.LeftButton == ButtonState.Released && IsLeftDown;
    public bool IsLeftJustReleased => _previousMouse.LeftButton == ButtonState.Pressed && !IsLeftDown;
}