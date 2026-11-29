using System;
using System.Collections.Generic;
using System.Threading;
using Core2D.Core.Collections;
using Core2D.Core.Input;
using Core2D.Core.Timing;
using Microsoft.Xna.Framework.Graphics;

namespace Core2D.Scenes;

public abstract class Scene
{
    public bool UpdatesBelow { get; }
    public bool DrawsBelow { get; }
    public bool IsCovered { get; private set; }
    protected TimerCollection Timers { get; }
    public bool HasEntered => _hasEntered;

    private readonly List<ISweepable> _groups;
    private SceneTransition? _pendingTransition;
    private bool _isUpdating;
    private bool _hasEntered;
    private bool _hasExited;



    protected Scene(bool updatesBelow = false, bool drawsBelow = false)
    {
        UpdatesBelow = updatesBelow;
        DrawsBelow = drawsBelow;
        IsCovered = false;
        Timers = new TimerCollection();

        _groups = new List<ISweepable>();
        _pendingTransition = null;
        _hasEntered = false;
        _hasExited = false;
    }



    public void Enter()
    {
        if (_hasEntered)
        {
            throw new InvalidOperationException("A scene instance can only enter once.");
        }

        _hasEntered = true;

        try
        {
            OnEnter();
            SweepGroups();
        }
        catch
        {
            _hasExited = true;
            Timers.CancelAll();
            throw;
        }
    }

    public SceneTransition? Update(SceneFrame frame)
    {
        EnsureLive();

        if (_isUpdating)
        {
            throw new InvalidOperationException("The scene is already updating");
        }

        _pendingTransition = null;
        _isUpdating = true;

        try
        {
            Timers.Advance(frame.Time.DeltaSeconds);

            if (frame.Input is InputSnapshot input)
            {
                OnInput(input);
            }

            OnMove(frame);
            OnResolve(frame);
            SweepGroups();
            OnCheckEnd(frame);

            return _pendingTransition;
        }
        finally
        {
            _isUpdating = false;
            _pendingTransition = null;
        }

    }

    public void Draw(SpriteBatch batch)
    {
        EnsureLive();
        OnDraw(batch);
        OnDrawUi(batch);
    }

    public void ResetInput()
    {
        OnResetInput();
    }

    public void Exit()
    {
        EnsureLive();

        _hasExited = true;
        IsCovered = false;

        try
        {
            ResetInput();
        }
        finally
        {
            Timers.CancelAll();
            OnExit();
        }
    }

    protected Group<T> TrackGroup<T>(Group<T> group) where T : class
    {
        if (group is null)
        {
            ArgumentNullException.ThrowIfNull(group);
        }

        _groups.Add(group);

        return group;
    }

    protected bool RequestTransition(SceneTransition request)
    {
        if (!_isUpdating || _hasExited || IsCovered || _pendingTransition.HasValue)
        {
            return false;
        }

        _pendingTransition = request;

        return true;
    }

    internal void Cover()
    {
        IsCovered = true;

        try
        {
            ResetInput();
            OnCovered();
        }
        catch
        {
            IsCovered = false;
            throw;
        }
    }

    internal void Uncover()
    {
        IsCovered = false;
        OnUncovered();
    }


    protected virtual void OnEnter() { }
    protected virtual void OnCovered() { }
    protected virtual void OnUncovered() { }
    protected virtual void OnInput(InputSnapshot input) { }
    protected virtual void OnResetInput() { }
    protected virtual void OnMove(SceneFrame frame) { }
    protected virtual void OnResolve(SceneFrame frame) { }
    protected virtual void OnCheckEnd(SceneFrame frame) { }
    protected virtual void OnDraw(SpriteBatch batch) { }
    protected virtual void OnDrawUi(SpriteBatch batch) { }
    protected virtual void OnExit() { }

    private void SweepGroups()
    {
        foreach (ISweepable group in _groups)
        {
            group.Sweep();
        }
    }

    private void EnsureLive()
    {
        if (!_hasEntered || _hasExited)
        {
            throw new InvalidOperationException("This operation requires a scene between Enter and Exit.");
        }
    }
}