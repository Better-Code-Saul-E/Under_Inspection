using Core2D.Core.Geometry;
using Core2D.UI;
using Microsoft.Xna.Framework.Content;

namespace Under_Inspection.Scenes;

public class SceneResources
{
    public UIStyle Style { get; }
    public FloatRect Screen { get; }
    public ContentManager Content { get; }



    public SceneResources(UIStyle style, FloatRect screen, ContentManager content)
    {
        Style = style;
        Screen = screen;
        Content = content;
    }
}