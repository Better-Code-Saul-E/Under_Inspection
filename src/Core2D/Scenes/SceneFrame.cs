using Core2D.Core.Input;
using Core2D.Core.Timing;

namespace Core2D.Scenes;

public readonly record struct SceneFrame
{
    public FrameTime Time { get; }
    public InputSnapshot? Input { get; }



    public SceneFrame(FrameTime time, InputSnapshot? input)
    {
        Time = time;
        Input = input;
    }
}