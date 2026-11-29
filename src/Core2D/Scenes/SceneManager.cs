using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.Scenes;

public sealed class SceneManager
{
    private readonly List<Scene> _stack = new List<Scene>();
    public int Count => _stack.Count;
    public Scene? Top => Count == 0 ? null : _stack[Count - 1];



    public void Start(Scene root)
    {
        if (root is null)
        {
            ArgumentNullException.ThrowIfNull(root);
        }

        if (Count != 0)
        {
            throw new InvalidOperationException("Scene manager already has a root.");
        }

        EnsureFresh(root);
        EnterTop(root);
    }
    public void Update(SceneFrame frame)
    {
        if (Count == 0)
        {
            return;
        }

        int topIndex = Count - 1;
        int lowestIndex = topIndex;


        while (lowestIndex > 0 && _stack[lowestIndex].UpdatesBelow)
        {
            lowestIndex--;
        }

        SceneTransition? request = _stack[topIndex].Update(frame);
        SceneFrame coveredFrame = new SceneFrame(frame.Time, null);

        for (int index = topIndex - 1; index >= lowestIndex; index--)
        {
            _stack[index].Update(coveredFrame);
        }

        if (request is SceneTransition transition)
        {
            ApplyTransition(transition);
        }
    }

    public void Draw(SpriteBatch batch)
    {
        if (Count == 0)
        {
            return;
        }

        int topIndex = Count - 1;
        int lowestIndex = topIndex;

        while (lowestIndex > 0 && _stack[lowestIndex].DrawsBelow)
        {
            lowestIndex--;
        }

        for (int index = lowestIndex; index <= topIndex; index++)
        {
            _stack[index].Draw(batch);
        }
    }

    public void Shutdown()
    {
        while (Count > 0)
        {
            ExitTop(uncoverBelow: false);
        }
    }

    private void ApplyTransition(SceneTransition transition)
    {
        switch (transition.Kind)
        {
            case SceneTransitionKind.Push:
                Scene next = CreateFreshScene(transition);
                _stack[Count - 1].Cover();
                EnterTop(next);
                break;

            case SceneTransitionKind.Pop:
                if (Count > 1)
                {
                    ExitTop(uncoverBelow: true);
                }

                break;

            case SceneTransitionKind.Replace:
                Scene nexts = CreateFreshScene(transition);
                ExitTop(uncoverBelow: false);
                EnterTop(nexts);
                break;

            default:
                throw new InvalidOperationException("Unkonwn scene transition kind");
        }
    }

    private void EnterTop(Scene scene)
    {
        _stack.Add(scene);

        try
        {
            scene.Enter();
        }
        catch
        {
            _stack.RemoveAt(Count - 1);
            Top?.Uncover();
            throw;
        }
    }

    private void ExitTop(bool uncoverBelow)
    {
        Scene scene = _stack[Count - 1];
        bool exitCompleted = false;

        try
        {
            scene.Exit();
            exitCompleted = true;
        }
        finally
        {
            _stack.RemoveAt(Count - 1);
            if (uncoverBelow || !exitCompleted)
            {
                Top?.Uncover();
            }
        }
    }

    private static Scene CreateFreshScene(SceneTransition transition)
    {
        Func<Scene> factory = transition.CreateScene ??
            throw new InvalidOperationException("This transition requires a scene factory");

        Scene scene = factory() ??
            throw new InvalidOperationException("The scene factory returned null");

        EnsureFresh(scene);

        return scene;
    }

    private static void EnsureFresh(Scene scene)
    {
        if (scene.HasEntered)
        {
            throw new InvalidOperationException("The scene instance has already entered");
        }
    }
}