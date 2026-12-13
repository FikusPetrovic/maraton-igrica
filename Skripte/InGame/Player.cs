using Godot;
using MaratonIgrica.Skripte;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public partial class Player : CharacterBody3D
{
	private const float cStrafeSpeed = 10.0f;
	private const float cForwardSpeed = 4.0f;
    private const int runGranica = 4;

	public double DistanceTraveled;
	private Label DistanceLabel;
	public int kmTraveled;
    private Label KmSplashtext;
    private Label stopwatchText;
    public static Player instance;
    [Export] private ColorRect pauseMenu;
    private Random rANDOMNESS = new Random();

    //private AnimationTree animTree;
    private AnimationPlayer animPlayer;
    //private AnimationNodeStateMachinePlayback animPlayback;

    private Camera3D cam;
    private Area3D NPCCollisionDetector;
    private Area3D NPCProximityDetector;
    private Timer InvincibilityTimer;
    private Timer PistaljkaTimer;
    private Timer BandazerTimer;
    [Export] private TextureProgressBar distProgressTex;
    private bool invincible;
    private int endlessLivesLeft = 5;

	public double timeSinceCrash; //curently useless
    public double elapsedRunTime;

    public float baseGlobalSpeed = 3f;
    public float globalSpeed = 3f; //kolko brzo se krece igrac u realnom svetu, ne gledajuci ovaj player input
	public float targetGlobalSpeed = 8f;
    public float baseTargetGlobalSpeed = 8f;
    public bool unlimitedTargetSpeed = false;
    public float baseAcceleration = .3f;
    public float acceleration = .3f;
    public float speedUponCrash = 1.5f;
    public float baseSpeedUponCrash = 1.5f;

    public float additionalSpeedFromAdrenaline = 0;
    public float skokLeft = 0;
    public float skokSpeed = 0;

    public double timeToKorak = 1;

    private bool canPause = true;

    public List<PowerupBase> PowerUps = new List<PowerupBase>();
    [Export] public AudioStreamPlayer[] koraci;



	[Signal] public delegate void GlobalSpeedChangedEventHandler(float newSpeed); //observer
	[Signal] public delegate void StopNPCSEventHandler(bool stop); //observer opet


    [Export] private PowerupIcon[] powerupIcons = new PowerupIcon[3];
    [Export] private TextureRect[] endlessHearts = new TextureRect[5];
    [Export] private bool DEBUG = false;
    [Export] private Control pistaljkaMobileButton;
    [Export] private Control skokMobileButton;

    public bool justPaused = false;

    private void SetupSkinmodel()
    {
        var scene = ResourceLoader.Load<PackedScene>(Autoload.Instance.SkinPath);
        if (scene == null)
        {
            return;
        }
        var inst = scene.Instantiate<Node3D>();
        AddChild(inst);
        inst.Name = "Model";
        inst.RotationDegrees = new Vector3(0, 90, 0);
        inst.Scale = new Vector3(0.2f, 0.2f, 0.2f);
        UnshadeModels.SetUnshaded(inst);

        var ap = ResourceLoader.Load<PackedScene>("res://Modeli/Skinovi/AnimationPlayerForPlayer.tscn");
        var apinst = ap.Instantiate<AnimationPlayer>();
        inst.AddChild(apinst);
        animPlayer = apinst;
    }

    public override void _Ready()
    {
        instance = this;
        DistanceLabel = GetParent().FindChild("DebugLabel") as Label;
        cam = GetParent().FindChild("Camera3D") as Camera3D;
        KmSplashtext = GetParent().FindChild("KmSplashtext") as Label;
        stopwatchText = GetParent().FindChild("StopwatchText") as Label;
        InvincibilityTimer = FindChild("InvincibilityTimer") as Timer;
        InvincibilityTimer.Timeout += UnInvincible;
        PistaljkaTimer = FindChild("PistaljkaTimer") as Timer;
        PistaljkaTimer.Timeout += PistaljkaSpriteShow;
        BandazerTimer = FindChild("BandazerTimer") as Timer;
        BandazerTimer.Timeout += BandazerSpriteShow;
        NPCCollisionDetector = FindChild("NPCCollisionDetector") as Area3D;
        NPCProximityDetector = FindChild("NPCProximityDetector") as Area3D;
        NPCCollisionDetector.BodyEntered += CrashIntoNPC;
        NPCProximityDetector.BodyExited += OnLeaveProximity;

        SetupSkinmodel();

        animPlayer.AnimationFinished += AnimChange;
        animPlayer.Play("Run");

        RefreshPowerups();

        if (Autoload.Instance.runLength != Autoload.RunLength.Endless)
            (endlessHearts[0].GetParent() as Control).Hide();


        if (Autoload.Instance.runLength == Autoload.RunLength.Polumaraton)
            distProgressTex.MaxValue = 21;
        else if (Autoload.Instance.runLength == Autoload.RunLength.Maraton)
            distProgressTex.MaxValue = 42;
        else if (Autoload.Instance.runLength == Autoload.RunLength.Endless)
            distProgressTex.Hide();
    }


    public override void _Process(double delta)
    {
        justPaused = false;
        if (Input.IsActionJustPressed("Pistaljka"))
        {
            Pistaljka();
        }
        if (Input.IsActionJustPressed("Skok"))
        { 
            Jump();
        }
        if (Input.IsActionJustPressed("ui_cancel") && !GetTree().Paused)
            Pause();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (baseGlobalSpeed < targetGlobalSpeed)
        {
            baseGlobalSpeed = Math.Clamp(baseGlobalSpeed + (float)delta * acceleration * (skokSpeed / 4 + 1), 0, targetGlobalSpeed);
            EmitSignal(SignalName.GlobalSpeedChanged, globalSpeed);
        }
        else if (unlimitedTargetSpeed)
        {
            baseGlobalSpeed += (float)delta * acceleration / 10f * (skokSpeed / 10 + 1);
            EmitSignal(SignalName.GlobalSpeedChanged, globalSpeed);
        }

        //if (Input.IsActionPressed("ui_select"))
        //	GetTree().ReloadCurrentScene(); ////////////RESET MAPE KAD KLIKNES SPACE, DEBUG


        Vector3 velocity = Velocity;

        Vector2 inputDir = Input.GetVector("ui_down", "ui_up", "ui_left", "ui_right");
        Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
        if (direction != Vector3.Zero)
        {
            velocity.X = direction.X * cForwardSpeed;
            velocity.Z = direction.Z * cStrafeSpeed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, cForwardSpeed);
            velocity.Z = Mathf.MoveToward(Velocity.Z, 0, cStrafeSpeed);
        }



        if (additionalSpeedFromAdrenaline > 0)
        {
            additionalSpeedFromAdrenaline = Math.Max(additionalSpeedFromAdrenaline - (float)delta / 2, 0);
            EmitSignal(SignalName.GlobalSpeedChanged, globalSpeed);
        }


        if (skokLeft != 0)
        {
            skokLeft = Math.Max(0, skokLeft - (float)delta);
            EmitSignal(SignalName.GlobalSpeedChanged, globalSpeed);
            velocity.Z *= 0.2f; ////sporiji strafe tokom skoka
            velocity.X = 0;
        }
        else if (skokSpeed != 0)
        {
            skokSpeed = 0;
            animPlayer.Play("Skoka_End");
            globalSpeed = baseGlobalSpeed + additionalSpeedFromAdrenaline + skokSpeed;
            EmitSignal(SignalName.GlobalSpeedChanged, globalSpeed);
            skokMobileButton.Show();
        }

        globalSpeed = baseGlobalSpeed + additionalSpeedFromAdrenaline + skokSpeed;

        Velocity = velocity;

        timeSinceCrash += delta;
        elapsedRunTime += delta;
        stopwatchText.Text = (Math.Floor(elapsedRunTime / 60)).ToString()
                + ":" + (Math.Floor(elapsedRunTime) % 60 < 10 ? "0" : "") + (Math.Floor(elapsedRunTime) % 60).ToString(); ;

        MoveAndSlide();

        var p = cam.Position;
        cam.Position = new Vector3(p.X, p.Y, Position.Z / 5);

		DistanceTraveled += delta * globalSpeed * 12;


        if (DEBUG)
        {
            string tmp = "\npowerups: \n";
            foreach (var item in PowerUps)
            {
                tmp += item.DisplayName + " , lvl:" + item.currentLevel + "\n";
            }
            DistanceLabel.Text = "dist: " + Math.Floor(DistanceTraveled).ToString() +
                "\nspeed: " + Math.Round(globalSpeed, 2).ToString() + "/" + targetGlobalSpeed + "\nacc:" + acceleration +
                "\nnpc count: " + GetParent().FindChild("NPCSpawner").GetChildCount() + tmp;
        }


        if (animPlayer.CurrentAnimation == "Run")
            animPlayer.SpeedScale = globalSpeed / 6f;
        else
            animPlayer.SpeedScale = 1;

        //timeToKorak -= delta * globalSpeed / 2;
        if (timeToKorak < 0)
        {
            koraci[rANDOMNESS.Next(koraci.Count())].Play();
            timeToKorak += 1;
        }

        if (DistanceTraveled >= 1000)
			PredjiKilometar();
        distProgressTex.Value = kmTraveled + DistanceTraveled / 1000;

    }

    public void CrashIntoNPC(Node3D other)
    {
        if (!invincible && globalSpeed > runGranica)
        {
            animPlayer.Play("Collision"); 
            timeSinceCrash = 0;
            if (PowerUps.OfType<Bandazer>().Any() && BandazerTimer.TimeLeft == 0)
            {
                (FindChild("Stitnik") as AudioStreamPlayer).Play();
                var b = PowerUps.OfType<Bandazer>().FirstOrDefault();
                baseGlobalSpeed *= Bandazer.speedUponCrashMultiplier[b.currentLevel-1];
                b.guiIcon.Modulate = Colors.DimGray;
                if (Autoload.Instance.runLength == Autoload.RunLength.Endless)
                    BandazerTimer.Start(Bandazer.cooldown[b.currentLevel-1]*2);
                else
                    BandazerTimer.Start(Bandazer.cooldown[b.currentLevel-1]);
            }
            else
            {
                (FindChild("Sudar") as AudioStreamPlayer).Play();
                baseGlobalSpeed = Math.Max(0, speedUponCrash);
                additionalSpeedFromAdrenaline = 0;

                if (Autoload.Instance.runLength == Autoload.RunLength.Endless)
                {
                    endlessLivesLeft--;
                    endlessHearts[endlessLivesLeft].Hide();
                    if (endlessLivesLeft == 0)
                    {
                        FinishRun();
                    }
                }
                if (skokSpeed != 0)
                {
                    skokLeft = 0;
                    skokSpeed = 0;
                    baseGlobalSpeed = 0;
                }
            }
            EmitSignal(SignalName.GlobalSpeedChanged, globalSpeed);
            (other as Npc).CrashIntoPlayer();
            InvincibilityTimer.Start();
            invincible = true;

        }
    }


    private void UnInvincible()
    {
        invincible = false;
    }


    private void AnimChange(StringName animThatFinished)
    {
        switch (animThatFinished)
        {
            case "Skoka_Start":
                animPlayer.Play("Skoka_End");
                (FindChild("SkokImpact") as AudioStreamPlayer).Play();
                break;
            default:
                animPlayer.Play("Run");
                break;
        }
    }


    public void PredjiKilometar()
    {
        DistanceTraveled -= 1000;

        kmTraveled++;

        if (Autoload.Instance.runLength == Autoload.RunLength.Polumaraton)
        {

            switch (kmTraveled)
			{
				case 7:
                    Autoload.Instance.currentArea = Autoload.Area.NBG;
                    break;

                case 15:
                    Autoload.Instance.currentArea = Autoload.Area.Kalis;
                    break;

                case 21:
                    FinishRun();
                    return;
            }
        }
        else if (Autoload.Instance.runLength == Autoload.RunLength.Maraton)
        {

            switch (kmTraveled)
            {
                case 14:
                    Autoload.Instance.currentArea = Autoload.Area.NBG;
                    break;

                case 30:
                    Autoload.Instance.currentArea = Autoload.Area.Kalis;
                    break;

                case 42:
                    FinishRun();
                    return;
                    break;
            }
        }
        else if (Autoload.Instance.runLength == Autoload.RunLength.Endless)
        {

        }




        if (kmTraveled % 3 == 0)
            PowerupDraft.instance.ShowDraft();
        KmSplashtext.Text = (kmTraveled) + "km";
        (KmSplashtext.FindChild("AnimationPlayer") as AnimationPlayer).Play("Fade");


    }


	/// ///////// POWERUPS

	public void RefreshPowerups()
	{
        speedUponCrash = 1.5f;
        if (PowerUps.OfType<Pistaljka>().Any())
        {
            (GetParent().FindChild("MobileControls").FindChild("Pist") as Button).Show();
        }
        if (PowerUps.OfType<Skok>().Any())
        {
            (GetParent().FindChild("MobileControls").FindChild("Skok") as Button).Show();
        }
        if (PowerUps.OfType<Adrenalin>().Any())
        {
            NPCProximityDetector.Monitoring = true;
            speedUponCrash -= PowerUps.OfType<Adrenalin>().First().currentLevel * 0.35f;
        }
        if (PowerUps.OfType<VazdusniDjonovi>().Any())
        {
            targetGlobalSpeed = baseTargetGlobalSpeed + VazdusniDjonovi.maxSpeedBoost[PowerUps.OfType<VazdusniDjonovi>().First().currentLevel-1];
            acceleration = baseAcceleration + VazdusniDjonovi.accelerationBoost[PowerUps.OfType<VazdusniDjonovi>().First().currentLevel-1];
            if (PowerUps.OfType<VazdusniDjonovi>().First().currentLevel >= 3)
            {
                unlimitedTargetSpeed = true;
            }
        }
        if (PowerUps.OfType<Bandazer>().Any())
        {
            
        }


        for (int i = 0; i < 3; i++)
        {
            if (i >= PowerUps.Count)
            {
                powerupIcons[i].Hide();
            }
            else
            {
                if (!powerupIcons[i].Visible)
                {
                    powerupIcons[i].Show();
                    powerupIcons[i].Texture = PowerUps[i].Icon;
                    var paren = powerupIcons[i].GetParent() as Control;
                    if (i>0)
                        paren.Position = new Vector2(paren.Position.X - 64, 928);
                    if (PowerUps[i].GetType() == typeof(Pistaljka))
                    {
                        powerupIcons[i].progressTimer = PistaljkaTimer;
                        (PowerUps[i] as Pistaljka).guiIcon = powerupIcons[i];
                    }
                    if (PowerUps[i].GetType() == typeof(Bandazer))
                    {
                        powerupIcons[i].progressTimer = BandazerTimer;
                        (PowerUps[i] as Bandazer).guiIcon = powerupIcons[i];
                    }
                }
                powerupIcons[i].SetLevelText(PowerUps[i].currentLevel);

            }
        }

    }

	public void Jump()
	{
        if (PowerUps.OfType<Skok>().Any() && skokLeft == 0 && globalSpeed > runGranica*0.75f)
        {
            skokLeft = 1f;
            skokSpeed = PowerUps.OfType<Skok>().FirstOrDefault().GetAdequateBoost();
            animPlayer.Play("Skoka_Start");
            (FindChild("Skoka") as AudioStreamPlayer).Play();
            skokMobileButton.Hide();
        }
    }

	public void Pistaljka()
	{
        if (PowerUps.OfType<Pistaljka>().Any() && PistaljkaTimer.TimeLeft == 0)
        {
            var p = PowerUps.OfType<Pistaljka>().FirstOrDefault();
            PistaljkaTimer.Start(p.GetAdequateCooldown());
            (FindChild("Pistaljka") as AudioStreamPlayer).Play();
            NpcSpawner.Instance.Pistaljka(p.currentLevel);
            p.guiIcon.Modulate = Colors.DimGray;
            pistaljkaMobileButton.Hide();
        }
	}

    private void PistaljkaSpriteShow()
    {
        PowerUps.OfType<Pistaljka>().FirstOrDefault().guiIcon.Modulate = Colors.White;
        pistaljkaMobileButton.Show();
    }
    private void BandazerSpriteShow()
    {
        PowerUps.OfType<Bandazer>().FirstOrDefault().guiIcon.Modulate = Colors.White;
    }

    public void OnLeaveProximity(Node3D other) //adrenialine
    {
        if (other.GetType() == typeof(Npc) && baseGlobalSpeed > runGranica) 
        {
            //PLAY SOUND
            additionalSpeedFromAdrenaline = PowerUps.OfType<Adrenalin>().FirstOrDefault().GetAdequateBoost();
            (FindChild("Adrenalin") as AudioStreamPlayer).Play();
        }
    }

    public void FinishRun()
    {

        if (Autoload.Instance.runLength == Autoload.RunLength.Endless)
        {
            Autoload.Instance.runTimeSeconds = (int)DistanceTraveled + kmTraveled * 1000;
            if (Autoload.Instance.runTimeSeconds > Autoload.Instance.highscoreendl)
                Autoload.Instance.highscoreendl = Autoload.Instance.runTimeSeconds;
        }
        else
        {
            Autoload.Instance.runTimeSeconds = (int)Math.Floor(elapsedRunTime);
            if (Autoload.Instance.runLength == Autoload.RunLength.Polumaraton &&
                (Autoload.Instance.runTimeSeconds < Autoload.Instance.highscorepolu ||
                Autoload.Instance.highscorepolu == 0)
                )
                Autoload.Instance.highscorepolu = Autoload.Instance.runTimeSeconds;
            else if (Autoload.Instance.runLength == Autoload.RunLength.Maraton &&
                    (Autoload.Instance.runTimeSeconds < Autoload.Instance.highscorefull) ||
                    Autoload.Instance.highscorefull == 0)
                    Autoload.Instance.highscorefull = Autoload.Instance.runTimeSeconds;

        }

        Autoload.Instance.SaveProgress();


        Callable.From(() => GetTree().ChangeSceneToFile("res://Scene/FinishAnim.tscn")).CallDeferred();
    }

    /*public void SubmitRunToLeaderboard()
    {
        string runType = Autoload.Instance.runLength.ToString().ToLower(); //polumaraton / maraton / endless
        double runTime = elapsedRunTime;
        string nickname = Autoload.Instance.Nickname;
        //nz jel ti treba irl timestamp isto da prosledim, ako treba dodaj sam ovde

        // --OVDE SUBMITUJ RUN NA DATABASE-- //
    }*/


    public void Pause()
    {
        if (justPaused)
            return;

        GetTree().Paused = !GetTree().Paused;
        pauseMenu.Visible = !pauseMenu.Visible;
        justPaused = true;
    }

    private void ExitToMenu()
    {
        GetTree().Paused = false;
        GetTree().ChangeSceneToFile("res://Scene/mainmenu.tscn");
    }

}
