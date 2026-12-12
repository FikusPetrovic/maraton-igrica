using Godot;
using System;

public partial class PauseMenu : ColorRect
{
	public override void _Process(double delta)
    {
        if (Player.instance.justPaused)
        {
            Player.instance.justPaused = false;
            (FindChild("Record") as AudioStreamPlayer).Play();
        } 
        else if (Input.IsActionJustPressed("ui_cancel"))
            Player.instance.Pause();
    }
}
