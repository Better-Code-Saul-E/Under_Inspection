using System;
using Microsoft.Xna.Framework;

namespace Core2D.Core.Geometry;

public readonly struct PlayArea
{
    public FloatRect Bounds { get; }



    public PlayArea(FloatRect bounds)
    {
        Bounds = bounds;
    }



    public bool TryHitSide(FloatRect start, Vector2 delta, BoundarySide side, out Contact hit)
    {
        hit = default;
        double distanceToSide;
        float outwardMovement;
        Vector2 normal;

        switch (side)
        {
            case BoundarySide.Left:
                distanceToSide = (double)start.Left - Bounds.Left;
                outwardMovement = -delta.X;
                normal = new Vector2(1f, 0f);
                break;

            case BoundarySide.Right:
                distanceToSide = (double)Bounds.Right - start.Right;
                outwardMovement = delta.X;
                normal = new Vector2(-1f, 0f);
                break;

            case BoundarySide.Top:
                distanceToSide = (double)start.Top - Bounds.Top;
                outwardMovement = -delta.Y;
                normal = new Vector2(0f, 1f);
                break;

            case BoundarySide.Bottom:
                distanceToSide = (double)Bounds.Bottom - start.Bottom;
                outwardMovement = delta.Y;
                normal = new Vector2(0f, -1f);
                break;

            default:
                return false;
        }

        if (!float.IsFinite(outwardMovement) || outwardMovement <= 0f ||
            distanceToSide < 0f || distanceToSide > outwardMovement)
        {
            return false;
        }

        hit = new Contact((float)(distanceToSide / outwardMovement), normal);
        return true;
    }

    public FloatRect ClampInside(FloatRect body)
    {
        float x = ClampAxis(body.X, Bounds.Left, Bounds.Right, Bounds.Width, body.Width);
        float y = ClampAxis(body.Y, Bounds.Top, Bounds.Bottom, Bounds.Height, body.Height);

        return new FloatRect(x, y, body.Width, body.Height);
    }

    private static float ClampAxis(float position, float nearEdge, 
        float farEdge, float boundsSize, float bodySize)
    {
        float maxPosition = nearEdge + (boundsSize - bodySize);

        if (maxPosition + bodySize > farEdge)
        {
            maxPosition = MathF.Max(nearEdge, FloatRect.MaxPositionForEdge(farEdge, bodySize));
        }

        return Math.Clamp(position, nearEdge, maxPosition);
    }
}
