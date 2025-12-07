using Avalonia;
using AvaloniaApplication;
using Godot;
using HotAvalonia;
using HotAvaloniaTests;
using JLeb.Estragonia;
using System;
using static Godot.Control;

public partial class RootNode : Node3D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        AppBuilder
            .Configure<App>()
            .UseGodot()
            .UseHotReload()
            .LogToTrace()
            .SetupWithoutStarting();

        var avaloniaControl = new AvaloniaControl();
        avaloniaControl.SetAnchorsPreset(LayoutPreset.FullRect);
        avaloniaControl.AnchorRight = 1;
        avaloniaControl.AnchorBottom = 1;
        avaloniaControl.GrowHorizontal = GrowDirection.Both;
        avaloniaControl.GrowVertical = GrowDirection.Both;
        avaloniaControl.FocusMode = FocusModeEnum.All;
        avaloniaControl.Control = new MainContent();
        AddChild(avaloniaControl);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
