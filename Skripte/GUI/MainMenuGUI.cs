using Godot;
using MaratonIgrica.Skripte;
using System;
using System.Threading.Tasks.Sources;

public partial class MainMenuGUI : Control
{
	[Export] public Control mainPage;
    [Export] public Control optionsPage;
    [Export] public Control changeSkinPage;
    [Export] public Control startGamePage;
    [Export] public Leaderboard leaderboard;
    private Autoload.RunLength rl;
    private Node3D model;

    private bool onMainScreenB4SkinSelect = true;

    public override void _Ready()
	{
        ChangeToMain();
        if (Autoload.Instance.SkinPath == null)
            SelectSkin("res://Modeli/Skinovi/Maratonac1_BezAnimacija.glb");
        else
            SelectSkin(Autoload.Instance.SkinPath);
    }

    public void SelectSkin(string path)
    {
        if (model != null)
        {
            model.QueueFree();
            model = null;
        }

        Autoload.Instance.SkinPath = path;

        var scene = ResourceLoader.Load<PackedScene>(path);
        if (scene == null)
        {
            return;
        }
        var inst = scene.Instantiate<Node3D>();
        GetParent().CallDeferred(Node.MethodName.AddChild, inst);
        inst.Name = "Model";
        inst.Position = new Vector3(-1.7f, -0.8f, -2);
        inst.RotationDegrees = new Vector3(0, 40, 0);
        inst.Scale = new Vector3(0.1f, 0.1f, 0.1f);
        model = inst;

        var ap = ResourceLoader.Load<PackedScene>("res://Modeli/Skinovi/AnimationPlayerForPlayer.tscn");
        var apinst = ap.Instantiate<AnimationPlayer>();
        inst.AddChild(apinst);
        apinst.Play("Idle");
        UnshadeModels.SetUnshaded(inst);
    }

    
    

    
    public void ChangeToMain()
	{
		mainPage.Show();
		optionsPage.Hide();
		changeSkinPage.Hide();
        startGamePage.Hide();

    }

    public void ChangeToOptions()
    {
        mainPage.Hide();
        optionsPage.Show();
        changeSkinPage.Hide();
        startGamePage.Hide();
    }

    public void ChangeToSkin()
    {
        if (mainPage.Visible)
            onMainScreenB4SkinSelect = true;
        else
            onMainScreenB4SkinSelect = false;

    mainPage.Hide();
        optionsPage.Hide();
        changeSkinPage.Show();
        startGamePage.Hide();
    }
    public void ChangeToStartGame()
    {
        mainPage.Hide();
        optionsPage.Hide();
        changeSkinPage.Hide();
        startGamePage.Show();
    }

    public void StartGame()
    {
        Autoload.Instance.runLength = rl;
        GetTree().ChangeSceneToFile("res://Scene/testScena.tscn");

    }

    public void MaratonSajt()
    {
        OS.ShellOpen("https://bgdmarathon.org/");
    }


    public void FinishChoosingSkin()
    {
        if (onMainScreenB4SkinSelect)
            ChangeToMain();
        else
            ChangeToStartGame();`
    }

    public void ExitGame()
    {
        GetTree().Quit();
    }


    public void SelectPolumaraton()
    {
        rl = Autoload.RunLength.Polumaraton;
        //sprite pokazi
    }
    public void SelectMaraton()
    {
        rl = Autoload.RunLength.Maraton;
        //sprite pokazi
    }
    public void SelectEndless()
    {
        rl = Autoload.RunLength.Endless;
        //sprite pokazi
    }


    public override void _Process(double delta)
	{

	}
}
