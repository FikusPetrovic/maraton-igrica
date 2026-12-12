using Godot;
using System;

public partial class PowerupIcon : TextureRect
{
	private TextureProgressBar progressTexture;
    public Timer progressTimer = null;

    public override void _Ready()
    {
        progressTexture = FindChild("TextureProgressBar") as TextureProgressBar;
    }

    public void SetLevelText(int i)
    {
        (FindChild("Level") as Label).Text = i.ToString();
    }

    public override void _Process(double delta)
    {
        if (progressTimer != null)
        {
            progressTexture.Value = (progressTimer.TimeLeft / progressTimer.WaitTime) * 100;
        }
    }
}
