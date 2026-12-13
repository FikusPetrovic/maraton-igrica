using Godot;
using System;

public partial class DraftButton : Button
{
	public PowerupBase powerup;
	public bool alreadyOwned = false;
    public int rednibroj;

    public override void _Ready()
    {
        Pressed += PickThis;
    }
    public override void _Process(double delta)
    {
        if (PowerupDraft.instance.drafting && Input.IsActionJustPressed((rednibroj+1).ToString()))
            PickThis();
    }

    public void PutPowerup(PowerupBase p)
	{
		powerup = p;
		(FindChild("Name") as Label).Text = powerup.DisplayName;
        (FindChild("Description") as Label).Text = powerup.Description;
        (FindChild("Level") as Label).Text = $"{powerup.currentLevel}→{powerup.currentLevel+1}";
        (FindChild("Icon") as TextureRect).Texture = powerup.Icon;
    }

    public void PickThis()
	{
		(GetParent() as PowerupDraft).PickDraft(powerup, alreadyOwned);
	}
}
