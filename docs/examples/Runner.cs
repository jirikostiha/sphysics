using Godot;
using SPhysics.Examples.Examples;

namespace SPhysics.Examples;

/// <summary> Draws every example once and saves it as a picture, then quits. </summary>
public partial class Runner : Node2D
{
    private static readonly (string Name, Action<CanvasItem> Draw)[] Pictures =
    [
        ("halley-return", HalleyReturn.Draw),
        ("orbit-determination", OrbitDetermination.Draw),
        ("hohmann-transfer", HohmannTransfer.Draw),
        ("figure-eight", FigureEight.Draw),
        ("earth-zones", EarthZones.Draw),
        ("bouncing-ball", BouncingBall.Draw),
        ("pulls-cancel", PullsCancel.Draw),
        ("escape-velocity", EscapeVelocity.Draw),
    ];

    private int _current;

    public override async void _Ready()
    {
        var folder = ProjectSettings.GlobalizePath("res://") + "../images/";
        System.IO.Directory.CreateDirectory(folder);

        for (_current = 0; _current < Pictures.Length; _current++)
        {
            QueueRedraw();
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            GetViewport().GetTexture().GetImage().SavePng(folder + Pictures[_current].Name + ".png");
        }

        GetTree().Quit();
    }

    public override void _Draw()
    {
        Canvas.Background(this);
        Pictures[_current].Draw(this);
    }
}
