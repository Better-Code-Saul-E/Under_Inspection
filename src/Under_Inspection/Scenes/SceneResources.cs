using System.Diagnostics;
using Core2D.Core.Geometry;
using Core2D.UI;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace Under_Inspection.Scenes;

public class SceneResources
{
    private readonly SoundEffect _buttonClick;
    private readonly SoundEffect _loadingEffect;
    private readonly Stopwatch _loadingTimer;
    private SoundEffectInstance? _loadingInstance;

    public UIStyle Style { get; }
    public FloatRect Screen { get; }
    public ContentManager Content { get; }



    public SceneResources(UIStyle style, FloatRect screen, ContentManager content)
    {
        Style = style;
        Screen = screen;
        Content = content;
        _buttonClick = content.Load<SoundEffect>("audio/button_register");

        _loadingTimer = new Stopwatch();
        _loadingEffect = content.Load<SoundEffect>("audio/main");
    }



    internal void PlayButtonClick()
    {
        _buttonClick.Play(volume: 0.01f, pitch: -0.10f, pan: 0f);
    }

    internal void StartLoadingSound()
    {
        StopLoadingSound();

        _loadingInstance = _loadingEffect.CreateInstance();
        _loadingInstance.Volume = 0.08f;
        _loadingInstance.Play();
        _loadingTimer.Restart();
    }

    internal void UpdateLoadingSound()
    {
        if (_loadingInstance is not null &&
            (_loadingTimer.Elapsed.TotalSeconds >= 30 ||
             _loadingInstance.State == SoundState.Stopped))
        {
            StopLoadingSound();
        }
    }

    internal void StopLoadingSound()
    {
        _loadingInstance?.Stop();
        _loadingInstance?.Dispose();
        _loadingInstance = null;
        _loadingTimer.Reset();
    }
}