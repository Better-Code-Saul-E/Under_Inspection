using System;
using Microsoft.Xna.Framework;

namespace Core2D.Graphics;

public sealed class VirtualViewport
{
    public int VirtualWidth { get; }
    public int VirtualHeight { get; }
    public float Scale { get; private set; }
    public Rectangle Destination { get; private set; }



    public VirtualViewport(int virtualWidth = 1920, int virtualHeight = 1080)
    {
        if (virtualWidth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(virtualWidth), "The virtual width must be positive.");
        }

        if (virtualHeight <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(virtualHeight), "The virtual height must be positive.");
        }

        VirtualWidth = virtualWidth;
        VirtualHeight = virtualHeight;

        Resize(virtualWidth, virtualHeight);
    }



    public void Resize(int windowWidth, int windowHeight)
    {
        // Keep the last usable layout until a positive size is available.
        if (windowWidth <= 1 || windowHeight <= 1)
        {
            return;
        }

        double scale = Math.Min(windowWidth / (double)VirtualWidth, windowHeight / (double)VirtualHeight);

        int width = (int)Math.Clamp(Math.Round(VirtualWidth * scale), 1, windowWidth);
        int height = (int)Math.Clamp(Math.Round(VirtualHeight * scale), 1, windowHeight);

        Scale = (float)scale;
        Destination = new Rectangle((windowWidth - width) / 2, (windowHeight - height) / 2, width, height);
    }

    // The pointer and destination both use back-buffer coordinates.
    public Vector2 ToVirtual(Point screen)
    {
        Rectangle destination = Destination;
        double relativeX = (screen.X - (double)destination.X) / destination.Width;
        double relativeY = (screen.Y - (double)destination.Y) / destination.Height;

        return new Vector2(
            (float)(relativeX * VirtualWidth),
            (float)(relativeY * VirtualHeight));
    }
}
