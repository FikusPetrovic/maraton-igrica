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
		Text = powerup.DisplayName.ToString();
	}

	public void PickThis()
	{
		GD.Print("IPICKED " + powerup);
		(GetParent() as PowerupDraft).PickDraft(powerup, alreadyOwned);
	}
}
