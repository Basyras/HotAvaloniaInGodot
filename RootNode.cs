using Avalonia;
using Godot;
using HotAvaloniaTests;
using JLeb.Estragonia;

public partial class RootNode : Node3D
{
    public override void _Ready()
    {
        var avaloniaControl = new AvaloniaControl();
        avaloniaControl.SetAnchorsPreset(Control.LayoutPreset.FullRect);

        AppBuilder
            .Configure<App>()
            .UseGodot()
            .SetupWithLifetime(new GodotSingleViewApplicationLifetime(avaloniaControl))
            .LogToTrace();

        AddChild(avaloniaControl);
    }

    public override void _Process(double delta)
    {
    }
}
