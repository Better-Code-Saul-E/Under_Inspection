using Microsoft.Xna.Framework;

namespace Core2D.Core.Motion;

public sealed class Mover
{
    public Vector2 Position { get; private set; }
    public Vector2 Velocity { get; set; }
    public Vector2 Acceleration { get; set; }



    public Mover(Vector2 position)
    {
        Position = position;
        Velocity = new Vector2(0, 0);
        Acceleration = new Vector2(0, 0);
    }



    public void MoveTo(Vector2 position)
    {
        Position = position;
    }

    public void Step(float deltaSeconds)
    {
        if (!float.IsFinite(deltaSeconds) || deltaSeconds <= 0f)
        {
            return;
        }

        Velocity += Acceleration * deltaSeconds;
        Position += Velocity * deltaSeconds;
    }
}