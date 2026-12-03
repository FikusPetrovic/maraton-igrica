using Godot;
using System;

public partial class Player : CharacterBody3D
{
	private const float cStrafeSpeed = 10.0f;
	private const float cForwardSpeed = 4.0f;

	public double DistanceTraveled;
	private Label DistanceLabel;

	private Area3D NPCCollisionDetector;

	public float globalSpeed = 1f; //kolko brzo se krece igrac u realnom svetu, ne gledajuci ovaj player input
	public float targetGlobalSpeed = 8f;
	public float acceleration = 1;

	[Signal] public delegate void GlobalSpeedChangedEventHandler(float newSpeed);

	public override void _Ready()
	{
		DistanceLabel = GetParent().FindChild("DistanceLabel") as Label;
		NPCCollisionDetector = FindChild("NPCCollisionDetector") as Area3D;
		NPCCollisionDetector.BodyEntered += CrashIntoNPC;
	}

	public void CrashIntoNPC(Node3D other)
	{
		//PLAY ANIAMTION
		globalSpeed = 1;
		(other as Npc).CrashIntoPlayer();
	}

	public override void _PhysicsProcess(double delta)
	{
		if (globalSpeed != targetGlobalSpeed) //ubrzaj ako si spor
		{
			globalSpeed = Math.Clamp(globalSpeed + (float)delta*acceleration, 0, targetGlobalSpeed);
			EmitSignal(SignalName.GlobalSpeedChanged, globalSpeed);
		}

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
		MoveAndSlide();

		DistanceTraveled += delta * globalSpeed;
		DistanceLabel.Text = "dist: " + Math.Floor(DistanceTraveled).ToString() + 
			"\nspeed: "+ Math.Floor(globalSpeed).ToString() + 
			"\nnpc count: "+ GetParent().FindChild("NPCSpawner").GetChildCount() ;

	}
}
