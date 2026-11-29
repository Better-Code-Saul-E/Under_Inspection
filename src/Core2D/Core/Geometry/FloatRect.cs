using System;
using Microsoft.Xna.Framework;

namespace Core2D.Core.Geometry;

public readonly record struct FloatRect
{
    // X and Y represent the top-left corner.
    public float X { get; }
    public float Y { get; }
    public float Width { get; }
    public float Height { get; }

    public float Left => X;
    public float Top => Y;
    public float Right => X + Width;
    public float Bottom => Y + Height;
    public Vector2 Center => new Vector2(X + Width * 0.5f, Y + Height * 0.5f);
    public Vector2 Size => new Vector2(Width, Height);
    public Vector2 Position => new Vector2(X, Y);

    internal bool HasArea => Left < Right && Top < Bottom;



    public FloatRect(float x, float y, float width, float height)
    {
        if (!float.IsFinite(x))
        {
            throw new ArgumentOutOfRangeException(nameof(x), "X must be finite.");
        }

        if (!float.IsFinite(y))
        {
            throw new ArgumentOutOfRangeException(nameof(y), "Y must be finite.");
        }

        if (width < 0f || !float.IsFinite(x + width))
        {
            throw new ArgumentOutOfRangeException(
                nameof(width), "Width must be nonnegative and yield a finite right edge.");
        }

        if (height < 0f || !float.IsFinite(y + height))
        {
            throw new ArgumentOutOfRangeException(
                nameof(height), "Height must be nonnegative and yield a finite bottom edge.");
        }

        X = x;
        Y = y;
        Width = width;
        Height = height;
    }



    public FloatRect MovedBy(Vector2 amount)
    {
        return new FloatRect(X + amount.X, Y + amount.Y, Width, Height);
    }

    public bool Contains(Vector2 point)
    {
        return point.X >= Left && point.X < Right &&
               point.Y >= Top && point.Y < Bottom;
    }

    public bool Intersects(FloatRect other)
    {
        float overlapLeft = MathF.Max(Left, other.Left);
        float overlapRight = MathF.Min(Right, other.Right);
        float overlapTop = MathF.Max(Top, other.Top);
        float overlapBottom = MathF.Min(Bottom, other.Bottom);

        return overlapLeft < overlapRight && overlapTop < overlapBottom;
    }

    internal static float MaxPositionForEdge(float edge, float size)
    {
        float position = edge - size;

        // Rounding up can put the far edge just past the limit.
        if (position + size > edge)
        {
            position = MathF.BitDecrement(position);
        }

        return position;
    }
}
