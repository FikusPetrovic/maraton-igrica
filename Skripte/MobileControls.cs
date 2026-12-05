using Godot;
using System;

public partial class MobileControls : Control
{

	public override void _Ready()
	{
		if (OS.GetName() != "Android")
			QueueFree();
	}


	public void LeftDown()
	{
		Input.ActionPress("ui_left");
	}

    public void LeftUp()
    {
        Input.ActionRelease("ui_left");
    }

    public void RightDown()
    {
        Input.ActionPress("ui_right");
    }

    public void RightUp()
    {
        Input.ActionRelease("ui_right");
    }


    public override void _Process(double delta)
	{
	}
}
