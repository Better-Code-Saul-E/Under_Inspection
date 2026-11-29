using Microsoft.Xna.Framework;

namespace Core2D.Core.Geometry;

public readonly record struct Contact
{
    public float Time { get; }
    public Vector2 Normal { get; }



    public Contact(float time, Vector2 normal)
    {
        Time = time;
        Normal = normal;
    }
}