using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class PowerupDraft : Control
{
	public static PowerupDraft instance;
    [Export] private PowerupBase[] preloadedPowerUps = [];
    public List<PowerupBase> NewPowerUps { get; private set; } = new();
    public DraftButton[] draftButtons = new DraftButton[3];
    [Export] public TextureRect[] draftBackgroundTextures = new TextureRect[3];
    [Export] public Control hidethis;
    public bool drafting = false;

    private Random r = new Random();

    public override void _Ready()
    {
        NewPowerUps.Clear();
        instance = this;

        foreach (PowerupBase powerUp in preloadedPowerUps)
        {
            if (OS.GetName() == "Android")
            {
                if (powerUp.DisplayName == "Pistaljka")
                    powerUp.Icon = GD.Load<Texture2D>("res://Teksture/Power Up Icons/pistaljkaFON.png");
                if (powerUp.DisplayName == "Skok")
                    powerUp.Icon = GD.Load<Texture2D>("res://Teksture/Power Up Icons/skokaFON.png");
            }

            if (powerUp != null)
            {
                NewPowerUps.Add(powerUp);
            }
        }

        int i = 0;
        //int j = 0;
        foreach (var c in GetChildren())
        {
            if (c.GetType() == typeof(DraftButton))
            {
                draftButtons[i] = c as DraftButton;
                i++;
            }
            /*else if (c.GetType() == typeof(TextureRect))
            {
                draftBackgroundTextures[j] = c as TextureRect;
                j++;
            }*/
        }
        Hide();
    }

    public void ShowDraft()
    {
        var playerPowerups = new List<PowerupBase>(Player.instance.PowerUps);
        playerPowerups.RemoveAll(item => item != null && item.maxLevel == item.currentLevel);
        if (Player.instance.PowerUps.Count == 3 && playerPowerups.Count == 0) //POWERUP CAP
        {
            return;
        }
        (FindChild("AudioStreamPlayer") as AudioStreamPlayer).Play();
        Show();
        GetTree().Paused = true;
        hidethis.Hide();

        int j = 0; //broj powerupova rn
        for (int i = 0; i < 3; i++)
        {
            if (playerPowerups.Count == 0)
                break;

            var rn = r.Next(playerPowerups.Count);
            draftButtons[j].PutPowerup(playerPowerups[rn]);
            draftButtons[j].alreadyOwned = true;
            draftButtons[j].rednibroj = j;
            playerPowerups.RemoveAt(rn);
            j++;
        }
        var currentPowerupPool = new List<PowerupBase>(NewPowerUps);
        while (j < draftButtons.Length)
        {
            if (currentPowerupPool.Count == 0 || Player.instance.PowerUps.Count == 3)
            {
                draftButtons[j].Hide();
                if (j == 1)
                    draftButtons[2].Hide();
                break;
            }
            else
            {
                var rn = r.Next(currentPowerupPool.Count);
                currentPowerupPool[rn].currentLevel = 0;
                draftButtons[j].PutPowerup(currentPowerupPool[rn]);
                draftButtons[j].alreadyOwned = false;
                draftButtons[j].rednibroj = j;
                currentPowerupPool.RemoveAt(rn);
            }
            j++;
        }
        for (int i = 0;i < draftBackgroundTextures.Length; i++)
        {
            if (i == j-1)
                draftBackgroundTextures[i].Show();
            else
                draftBackgroundTextures[i].Hide();
        }
        drafting = true;
    }

    public void PickDraft(PowerupBase power, bool owned)
    {
        drafting = false;
        (FindChild("AudioStreamPlayer") as AudioStreamPlayer).Stop();
        GetTree().Paused = false;
        hidethis.Show();
        if (owned)
        {
            Player.instance.PowerUps.Find(p => p != null && p.GetType() == power.GetType()).currentLevel++;
        }
        else
        {
            NewPowerUps.Remove(power);
            power.currentLevel = 1;
            Player.instance.PowerUps.Add(power);
        }
        Player.instance.RefreshPowerups();
        Hide();
    }
}
