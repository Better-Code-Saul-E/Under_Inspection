using System;

namespace Core2D.Scenes;

public readonly struct SceneTransition
{
    public SceneTransitionKind Kind { get; }
    public Func<Scene>? CreateScene { get; }



    public SceneTransition(SceneTransitionKind kind, Func<Scene> createScene)
    {
        Kind = kind;
        CreateScene = createScene;
    }



    public static SceneTransition Push(Func<Scene> create)
    {
        if (create is null)
        {
            ArgumentNullException.ThrowIfNull(create);
        }
        
        return new SceneTransition(SceneTransitionKind.Push, create);
    }

    public static SceneTransition Pop()
    {
        return new SceneTransition(SceneTransitionKind.Pop, null);
    }

    public static SceneTransition Replace(Func<Scene> create)
    {
        if (create is null)
        {
            ArgumentNullException.ThrowIfNull(create);
        }

        return new SceneTransition(SceneTransitionKind.Replace, create);
    }
}