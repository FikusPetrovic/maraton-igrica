using Godot;
using System;

public partial class MobileControls : Control
{

	public override void _Ready()
	{
		if (OS.GetName() != "Android")
			Hide();
        else
            Show();

        (FindChild("Pist") as Button).Hide();
        (FindChild("Skok") as Button).Hide();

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

    public void PressSkok()
    {
        Player.instance.Jump();
        
    }

    public void PressPistaljka()
    {
        Player.instance.Pistaljka();
    }



    public override void _Process(double delta)
	{
	}
}
