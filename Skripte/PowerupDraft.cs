using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class PowerupDraft : Control
{
	public static PowerupDraft instance;
    [Export] private PowerupBase[] preloadedPowerUps = [];
    public List<PowerupBase> NewPowerUps { get; private set; } = new();
    public DraftButton[] draftButtons = new DraftButton[4];

    private Random r = new Random();

    public override void _Ready()
    {
        NewPowerUps.Clear();
        instance = this;

        foreach (PowerupBase powerUp in preloadedPowerUps)
        {
            if (powerUp != null)
            {
                NewPowerUps.Add(powerUp);
            }
        }

        int i = 0;
        foreach (var button in GetChildren())
        {
            if (button.GetType() == typeof(DraftButton)) {
                draftButtons[i] = button as DraftButton;
                i++;
            }

        }
        Hide();
    }

    public void ShowDraft()
	{

        var playerPowerups = new List<PowerupBase>(Player.instance.PowerUps);
        playerPowerups.RemoveAll(item => item != null && item.maxLevel == item.currentLevel);

        if (playerPowerups.Count + NewPowerUps.Count == 0)
        {
            return;
        }
        Show();
        GetTree().Paused = true;

        int j = 0;
        for (int i = 0; i < 2; i++)
        {
            if (playerPowerups.Count == 0)
                break;

            var rn = r.Next(playerPowerups.Count);
            draftButtons[j].PutPowerup(playerPowerups[rn]);
            draftButtons[j].alreadyOwned = true;
            playerPowerups.RemoveAt(rn);
            j++;
        }
        var currentPowerupPool = new List<PowerupBase>(NewPowerUps);
        while (j < draftButtons.Length)
        {
            if (currentPowerupPool.Count == 0)
            {
                draftButtons[j].Hide();
                break;
            }

            var rn = r.Next(currentPowerupPool.Count);
            draftButtons[j].PutPowerup(currentPowerupPool[rn]);
            draftButtons[j].alreadyOwned = false;
            currentPowerupPool.RemoveAt(rn);
            j++;
        }
	}

    public void PickDraft(PowerupBase power, bool owned)
    {
        GetTree().Paused = false;
        if (owned)
        {
            Player.instance.PowerUps.Find(p => p != null && p.GetType() == power.GetType()).currentLevel++;
        }
        else
        {
            NewPowerUps.Remove(power);
            Player.instance.PowerUps.Add(power);
        }
        Player.instance.RefreshPowerups();
        Hide();
    }
}
