using Godot;
using MaratonIgrica.Skripte;
using System;

public partial class StartCutscene : Node3D
{
    //HAOS OD KATSCENE


    private AnimationPlayer animPlayer;
    private Node3D player;
    private double runLeft = 4;
    private Camera3D cam;

    //NiskiStart
    //NiskiStart_Idle
    //NiskiStart_Ready_Idle

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
        SetupSkinmodel();
        cam = FindChild("Camera3D") as Camera3D;
        UnshadeModels.SetUnshaded(this);
        cam.Position = new Vector3(9.85f, 3.6f, 63.3f);
        cam.RotationDegrees = new Vector3(-20, 40, 0);
        animPlayer.AnimationFinished += run;
        //(FindChild("TIME") as Label).Text = (Autoload.Instance.runTimeSeconds/60).ToString()
        //    + ":" + (Autoload.Instance.runTimeSeconds % 60).ToString();
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("ui_cancel"))
            GetTree().ChangeSceneToFile("res://Scene/testScena.tscn");


        runLeft -= delta;
        if (runLeft <= 2 && animPlayer.CurrentAnimation == "NiskiStart_Idle")
        {
            cam.Position = new Vector3(-4, 1, 58);
            cam.RotationDegrees = new Vector3(-10, -45, 0);
            animPlayer.Play("NiskiStart_Ready_Idle");
        }
        if (runLeft <= 0 && cam.Position.X != 0)
        {
            cam.Position = new Vector3(0, 13, 45);
            cam.RotationDegrees = new Vector3(-40, 180, 0);
        }
        if (runLeft <= -0.5f)
        {
            if (animPlayer.CurrentAnimation == "NiskiStart_Ready_Idle")
            {
                animPlayer.Play("NiskiStart");
            }
            player.Position = new Vector3(0, 0, player.Position.Z + (float)delta * 30);
        }
        if (runLeft <= -2)
            GetTree().ChangeSceneToFile("res://Scene/testScena.tscn");
    }

    public void run(StringName otr)
    {
        if (otr == "NiskiStart")
            animPlayer.Play("Run");
    }

    public void ZAVRSI()
    {
        GetTree().ChangeSceneToFile("res://Scene/mainmenu.tscn");
    }

    

    private void SetupSkinmodel()
    {
        PackedScene scene = null;
        if (string.IsNullOrEmpty(Autoload.Instance.SkinPath))
            scene = ResourceLoader.Load<PackedScene>("res://Modeli/Skinovi/Klaudije.glb");
        else
            scene = ResourceLoader.Load<PackedScene>(Autoload.Instance.SkinPath);
        player = scene.Instantiate<Node3D>();
        AddChild(player);
        player.Name = "Model";
        player.Position = new Vector3(0, 0, 50f);
        player.Scale = new Vector3(0.5f, 0.5f, 0.5f);
        UnshadeModels.SetUnshaded(player);

        var ap = ResourceLoader.Load<PackedScene>("res://Modeli/Skinovi/AnimationPlayerForPlayer.tscn");
        var apinst = ap.Instantiate<AnimationPlayer>();
        player.AddChild(apinst);
        animPlayer = apinst;
        animPlayer.Play("NiskiStart_Idle");
    }
}
