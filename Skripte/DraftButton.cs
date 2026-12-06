using Godot;
using System;

public partial class DraftButton : Button
{
	public PowerupBase powerup;
	public bool alreadyOwned = false;

    public override void _Ready()
    {

        Pressed += PickThis;
    }

	public void PutPowerup(PowerupBase p)
	{
		powerup = p;
		Text = powerup.DisplayName + ": " + powerup.Description;
	}

	public void PickThis()
	{
		(GetParent() as PowerupDraft).PickDraft(powerup, alreadyOwned);
	}
}
