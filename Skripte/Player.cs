using Godot;
using System;
using System.Collections.Generic;
using System.Linq;

public partial class Player : CharacterBody3D
{
	private const float cStrafeSpeed = 10.0f;
	private const float cForwardSpeed = 4.0f;

	public double DistanceTraveled;
	private Label DistanceLabel;
	public int kmTraveled;
    private Label KmSplashtext;
    public static Player instance;

    private Area3D NPCCollisionDetector;
    private Timer InvincibilityTimer;
	private bool invincible;

	public double timeSinceCrash; //curently useless

	public bool STOP = false;
    public float globalSpeed = 1f; //kolko brzo se krece igrac u realnom svetu, ne gledajuci ovaj player input
	public float targetGlobalSpeed = 8f;
    public float baseTargetGlobalSpeed = 8f;
    public float acceleration = .3f;

	public List<PowerupBase> PowerUps = new List<PowerupBase>();

	[Signal] public delegate void GlobalSpeedChangedEventHandler(float newSpeed); //observer
	[Signal] public delegate void StopNPCSEventHandler(bool stop); //observer opet


    public override void _Ready()
    {
        instance = this;
        DistanceLabel = GetParent().FindChild("DebugLabel") as Label;
        KmSplashtext = GetParent().FindChild("KmSplashtext") as Label;
        InvincibilityTimer = FindChild("InvincibilityTimer") as Timer;
		InvincibilityTimer.Timeout += UnInvincible;
        NPCCollisionDetector = FindChild("NPCCollisionDetector") as Area3D;
		NPCCollisionDetector.BodyEntered += CrashIntoNPC;

		//PowerUps.Add(GD.Load<Pistaljka>("res://PowerupResources/PistaljkaPowerup.tres"));

    }


    public override void _Process(double delta)
    {
		if (Input.IsActionJustPressed("Pistaljka") && PowerUps.OfType<Pistaljka>().Any()) //i proveri jel je imas lol
			Pistaljka();
    }

    public override void _PhysicsProcess(double delta)
	{
		//if (globalSpeed != targetGlobalSpeed) //ubrzaj ako si spor
		//{
			if (globalSpeed < targetGlobalSpeed)
			{
				globalSpeed = Math.Clamp(globalSpeed + (float)delta * acceleration, 0, targetGlobalSpeed);
            }
			else
			{
				globalSpeed += (float)delta * acceleration / 20f;
            }
            EmitSignal(SignalName.GlobalSpeedChanged, globalSpeed); //might aswell change this to just be physicsprocess in all
        //}

		if (Input.IsActionPressed("ui_select"))
			GetTree().ReloadCurrentScene();


		Vector3 velocity = Velocity;

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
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

		Velocity = velocity;

		timeSinceCrash += delta;

		string tmp = "\npowerups: \n";
        foreach (var item in PowerUps)
        {
			tmp += item.DisplayName + " , lvl:" + item.currentLevel + "\n";
        }

		if (!STOP)
		{
			MoveAndSlide();
			DistanceTraveled += delta * globalSpeed * 10;
		}
		DistanceLabel.Text = "dist: " + Math.Floor(DistanceTraveled).ToString() + 
			"\nspeed: "+ Math.Floor(globalSpeed).ToString() + 
			"\nnpc count: "+ GetParent().FindChild("NPCSpawner").GetChildCount() + tmp ;

		if (DistanceTraveled >= 1000)
			PredjiKilometar();
	}

    public void CrashIntoNPC(Node3D other)
    {
        if (!invincible)
        {
            timeSinceCrash = 0;
            //PLAY ANIAMTION
            globalSpeed = 1;
            (other as Npc).CrashIntoPlayer();
            InvincibilityTimer.Start();
            invincible = true;
        }
    }

    private void UnInvincible()
    {
        invincible = false;
    }

    public void PredjiKilometar()
    {
        DistanceTraveled -= 1000;
        kmTraveled++;
        KmSplashtext.Text = (kmTraveled + 1) + "km";
        (KmSplashtext.FindChild("AnimationPlayer") as AnimationPlayer).Play("Fade");

        if (Autoload.Instance.runLength == Autoload.RunLength.Polumaraton)
        {
            PowerupDraft.instance.ShowDraft();
            switch (kmTraveled)
			{
				case 1:
					break;

				case 21:
					QueueFree();
					break;
			}
        }
        else if (Autoload.Instance.runLength == Autoload.RunLength.Maraton)
        {
            switch (kmTraveled)
            {
                case 42:
                    QueueFree();
                    break;
            }
        }
        else if (Autoload.Instance.runLength == Autoload.RunLength.Endless)
        {

        }
    }

	public void StopResumeNPCs()
	{
		STOP = !STOP;
		EmitSignal(SignalName.StopNPCS, STOP);
	}

	public void RefreshPowerups()
	{

	}

	public void Jump()
	{

	}

	public void Pistaljka()
	{
		//play sound
		NpcSpawner.Instance.Pistaljka();
	}
}
