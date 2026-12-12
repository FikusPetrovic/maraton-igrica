using Godot;
using MaratonIgrica.Skripte;
using System;

public partial class Npc : CharacterBody3D
{
	private float strafeSpeed = 7.0f;
	public float ownSpeed = 2f;
    public float targetOwnSpeed = 3f; //NE RACUNA SE OVDE
	private float acceleration = .5f;
    public int widthOfLane = 7;

    private Vector3 direction;
    private Timer ChangeDirectionTimer;


	private Player player;
	private float localSpeed;
	Random r;
    private AnimationPlayer animPlayer;

    public override void _Ready()
    {
        r = new Random();
        ChangeDirectionTimer = FindChild("Timer") as Timer;
        player = GetParent().GetParent().FindChild("Player") as Player;

		ChangeDirectionTimer.WaitTime = r.NextDouble() / 2 + 0.25;
        ChangeDirectionTimer.Timeout += ChangeDir;

		IzracunajTargetOwnSpeed();
        player.GlobalSpeedChanged += GlobalSpeedChange;
		GlobalSpeedChange(player.globalSpeed);
		ChangeDir();
    }

    public void SetupSkinmodel(PackedScene scene)
    {
        if (scene == null)
        {
            return;
        }
        var inst = scene.Instantiate<Node3D>();
        AddChild(inst);
        inst.Name = "Model";
        inst.RotationDegrees = new Vector3(0, 90, 0);
        inst.Scale = new Vector3(0.175f, 0.175f, 0.175f);
        UnshadeModels.SetUnshaded(inst);

        var ap = ResourceLoader.Load<PackedScene>("res://Modeli/Skinovi/AnimationPlayerForPlayer.tscn");
        var apinst = ap.Instantiate<AnimationPlayer>();
        inst.AddChild(apinst);
        animPlayer = apinst;
        apinst.Play("Run");
        animPlayer.AnimationFinished += AnimChange;
    }

    public void IzracunajTargetOwnSpeed()
	{
		targetOwnSpeed = (float)(1 + r.NextDouble() * 4);

    }

	private void GlobalSpeedChange(float newSpeed)
	{
		localSpeed = (ownSpeed - newSpeed)*3; /////UYGH
	}

	public void ChangeDir()
	{
		if (ChangeDirectionTimer.WaitTime != 0.5f) //zbog pistaljke
			ChangeDirectionTimer.WaitTime = 0.5f;
		ChangeDirectionTimer.Start();

		int randomValue = r.Next(6);
		if (randomValue == 0 && Position.Z < widthOfLane)
		{
			direction = new Vector3(1, 0, 0.15f);
		}
        else if (randomValue == 1 && Position.Z > -widthOfLane)
        {
            direction = new Vector3(1, 0, -0.15f);
        }
		else
		{
            direction = new Vector3(1, 0, 0);
        }
    }

	public void DoPistaljka(int level)
    {
        ChangeDirectionTimer.WaitTime = .3;
        ChangeDirectionTimer.Start();
		
        direction = new Vector3(1, 0, 1f * Math.Sign(Position.Z - player.Position.Z) * Pistaljka.strafeMultiplier[level-1]* Math.Max((60 - Position.X + player.Position.X) / Pistaljka.distanceMultiplier[level - 1],0));
		if (direction.Z == 0) {
            direction = new Vector3(1, 0, 1f * Math.Max((60 - Position.X + player.Position.X) / 50, 0));
        }

    }

	public void CrashIntoPlayer()
	{
		ownSpeed = 0;
        animPlayer.Play("Collision");
    }

    public override void _PhysicsProcess(double delta)
	{
		if (ownSpeed != targetOwnSpeed)
		{
            ownSpeed = Math.Clamp(ownSpeed + (float)delta * acceleration, 0, targetOwnSpeed);
        }

		Vector3 velocity = Velocity;
		velocity.X = direction.X * localSpeed;
		velocity.Z = direction.Z * strafeSpeed;

		Velocity = velocity;
		MoveAndSlide();

		if (Position.X < -35 || Position.X > 81) //ubij kad ode van ekrana
			QueueFree();

		Position = new Vector3(Position.X, Position.Y, Math.Clamp(Position.Z, -widthOfLane, widthOfLane));


        if (animPlayer.CurrentAnimation == "Run")
            animPlayer.SpeedScale = ownSpeed / 6f;
        else
            animPlayer.SpeedScale = 1;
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
}
