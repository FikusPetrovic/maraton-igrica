using Godot;
using MaratonIgrica.Skripte;
using System;

public partial class EndCutscene : Node3D
{
    //HAOS SPAGHETTI OVO ONO

    private AnimationPlayer animPlayer;
    private Node3D player;
    private double runLeft = .6f;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        SetupSkinmodel();
        UnshadeModels.SetUnshaded(this);
        if (Autoload.Instance.runLength != Autoload.RunLength.Endless)
        { 
            (FindChild("TIME") as Label).Text = (Autoload.Instance.runTimeSeconds / 60).ToString()
                + ":" + (Autoload.Instance.runTimeSeconds % 60 < 10 ? "0" : "") + (Autoload.Instance.runTimeSeconds % 60).ToString(); 
        }
        else
        {
            (FindChild("Tvoje vreme") as Label).Text = "TVOJA DISTANCA";
            (FindChild("TIME") as Label).Text = (Autoload.Instance.runTimeSeconds / 1000).ToString() +
            "." + (Autoload.Instance.runTimeSeconds % 1000).ToString() + "km";
        }
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        runLeft -= delta;
        if (runLeft <= 0 && animPlayer.CurrentAnimation == "Run")
            animPlayer.Play("Victory");
        player.Position = new Vector3(0, 0, player.Position.Z + (float)delta * 45);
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
        player.Position = new Vector3(0, 0, -25f);
        player.Scale = new Vector3(0.5f, 0.5f, 0.5f);
        UnshadeModels.SetUnshaded(player);

        var ap = ResourceLoader.Load<PackedScene>("res://Modeli/Skinovi/AnimationPlayerForPlayer.tscn");
        var apinst = ap.Instantiate<AnimationPlayer>();
        player.AddChild(apinst);
        animPlayer = apinst;
        animPlayer.Play("Run");
    }
}
