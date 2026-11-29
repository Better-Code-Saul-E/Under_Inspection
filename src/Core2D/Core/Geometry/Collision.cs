using System;
using Microsoft.Xna.Framework;

namespace Core2D.Core.Geometry;

public static class Collision
{
    public static bool TryGetOverlap(FloatRect a, FloatRect b, out Vector2 separation)
    {
        separation = default;

        if (!a.Intersects(b))
        {
            return false;
        }

        float moveLeft = b.Left - a.Right;
        float moveRight = b.Right - a.Left;
        float moveUp = b.Top - a.Bottom;
        float moveDown = b.Bottom - a.Top;

        float moveX = MathF.Abs(moveLeft) <= moveRight ? moveLeft : moveRight;
        float moveY = MathF.Abs(moveUp) <= moveDown ? moveUp : moveDown;

        if (MathF.Abs(moveX) <= MathF.Abs(moveY))
        {
            moveX = CorrectRoundedMove(a.X, a.Width, b.Left, b.Right, moveX);
            separation = new Vector2(moveX, 0f);
        }
        else
        {
            moveY = CorrectRoundedMove(a.Y, a.Height, b.Top, b.Bottom, moveY);
            separation = new Vector2(0f, moveY);
        }

        return true;
    }

    public static bool TrySweep(FloatRect startA, Vector2 deltaA,
        FloatRect startB, Vector2 deltaB, out Contact hit)
    {
        hit = default;
        double relativeX = (double)deltaA.X - deltaB.X;
        double relativeY = (double)deltaA.Y - deltaB.Y;

        if (!startA.HasArea || !startB.HasArea ||
            !double.IsFinite(relativeX) || !double.IsFinite(relativeY))
        {
            return false;
        }

        if (!TryGetAxisTimes(
                startA.Left, startA.Right, startB.Left, startB.Right, relativeX,
                out double entryX, out double exitX))
        {
            return false;
        }

        if (!TryGetAxisTimes(
                startA.Top, startA.Bottom, startB.Top, startB.Bottom, relativeY,
                out double entryY, out double exitY))
        {
            return false;
        }

        double entry = Math.Max(entryX, entryY);
        double exit = Math.Min(exitX, exitY);

        if (entry < 0d || entry > 1d || entry >= exit)
        {
            return false;
        }

        Vector2 normal = entryX >= entryY
            ? new Vector2(-Math.Sign(relativeX), 0f)
            : new Vector2(0f, -Math.Sign(relativeY));

        hit = new Contact((float)entry, normal);
        return true;
    }

    private static bool TryGetAxisTimes(double minA, double maxA, 
        double minB, double maxB, double movement,
        out double entry, out double exit)
    {
        if (movement == 0d)
        {
            // A stationary axis that overlaps places no limit on the sweep.
            entry = double.NegativeInfinity;
            exit = double.PositiveInfinity;
            return minA < maxB && minB < maxA;
        }

        double firstTouch = (minB - maxA) / movement;
        double secondTouch = (maxB - minA) / movement;
        entry = Math.Min(firstTouch, secondTouch);
        exit = Math.Max(firstTouch, secondTouch);
        return true;
    }

    private static float CorrectRoundedMove(
        float start, float size, float targetMin, float targetMax, float move)
    {
        float end = start + move;

        // Check that applying the move actually clears the overlap.
        if (move < 0f && end + size > targetMin)
        {
            float maxEnd = FloatRect.MaxPositionForEdge(targetMin, size);
            float correctedMove = maxEnd - start;

            return start + correctedMove > maxEnd
                ? MathF.BitDecrement(correctedMove)
                : correctedMove;
        }

        if (move > 0f && end < targetMax)
        {
            return MathF.BitIncrement(move);
        }

        return move;
    }
}
