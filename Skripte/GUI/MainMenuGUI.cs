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
    //[Export] public Leaderboard leaderboard;
    private Autoload.RunLength rl;
    private Node3D model;

    [Export] public AnimatedSprite2D poluSprite;
    [Export] public AnimatedSprite2D maraSprite;
    [Export] public AnimatedSprite2D endSprite;
    [Export] public Label poluHighscore;
    [Export] public Label maraHighscore;
    [Export] public Label endHighscore;

    private bool onMainScreenB4SkinSelect = true;
    public bool canRotateSkin = false;

    private void PlayClick()
    {
        (FindChild("ClickMenu") as AudioStreamPlayer).Play();
    }

    public void doRotate()
    {
        canRotateSkin = true;
    }
    public void dontRotate()
    {
        canRotateSkin = false;
    }

    public float Sensitivity = -0.01f;

    private bool _isDragging;
    private float _yaw;


    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mouseButton && mouseButton.ButtonIndex == MouseButton.Left)
        {
            if (!mouseButton.Pressed || canRotateSkin)
                _isDragging = mouseButton.Pressed;
        }
        else if (@event is InputEventMouseMotion mouseMotion && _isDragging)
        {
            _yaw -= mouseMotion.Relative.X * Sensitivity;
            model.Rotation = new Vector3(model.Rotation.X, _yaw, model.Rotation.Z);
        }
    }


    public override void _Ready()
	{
        ChangeToMain();

        SelectMaraton();
        Autoload.Instance.LoadProgress();
        if (Autoload.Instance.SkinPath == null)
            SelectSkin("res://Modeli/Skinovi/MaratonacMain_Export.glb");
        else
            SelectSkin(Autoload.Instance.SkinPath);
        _yaw = model.Rotation.Y;

        if (Autoload.Instance.highscorepolu != 0)
            poluHighscore.Text = "Najbrže vreme: " + (Autoload.Instance.highscorepolu / 60).ToString()
            + ":" + (Autoload.Instance.highscorepolu % 60).ToString();
        else
            poluHighscore.Text = "21km, ~4 min";

        if (Autoload.Instance.highscorefull != 0)
            maraHighscore.Text = "Najbrže vreme: " + (Autoload.Instance.highscorefull / 60).ToString()
            + ":" + (Autoload.Instance.highscorefull % 60).ToString();
        else
            maraHighscore.Text = "42km, ~7 min";


        if (Autoload.Instance.highscoreendl != 0)
        endHighscore.Text = "Najdalje: " + (Autoload.Instance.highscoreendl/1000).ToString() +
            "." + (Autoload.Instance.highscoreendl % 1000).ToString() + "km";
        else
            endHighscore.Text = "5 života";
    }

    public void SelectSkin(string path)
    {
        PlayClick();
        if (GodotObject.IsInstanceValid(model))
        {
            model.QueueFree();
        }
        model = null;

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

        var ap = ResourceLoader.Load<PackedScene>("res://Modeli/Skinovi/AnimationPlayerForPlayer.tscn");
        var apinst = ap.Instantiate<AnimationPlayer>();
        inst.AddChild(apinst);
        apinst.Play("Idle");
        UnshadeModels.SetUnshaded(inst);

        var script = GD.Load<CSharpScript>("res://Skripte/GUI/WaitImRotated.cs");
        model = inst;
        //model = GodotObject.InstanceFromId(inst.GetInstanceId()) as WaitImRotated;
        //GD.Print(model == null);
        //inst.SetScript(script); GD.Print(model == null);

        Autoload.Instance.SaveProgress();
    }

    
    

    
    public void ChangeToMain()
	{
        PlayClick();
        mainPage.Show();
		optionsPage.Hide();
		changeSkinPage.Hide();
        startGamePage.Hide();

    }

    public void ChangeToOptions()
    {
        PlayClick();
        mainPage.Hide();
        optionsPage.Show();
        changeSkinPage.Hide();
        startGamePage.Hide();
    }

    public void ChangeToSkin()
    {
        PlayClick();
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
        PlayClick();
        mainPage.Hide();
        optionsPage.Hide();
        changeSkinPage.Hide();
        startGamePage.Show();
    }

    public void StartGame()
    {
        Autoload.Instance.runLength = rl;
        Autoload.Instance.currentArea = Autoload.Area.Centar;
        GetTree().ChangeSceneToFile("res://Scene/StartAnim.tscn");

    }

    public void MaratonSajt()
    {
        PlayClick();
        OS.ShellOpen("https://bgdmarathon.org/");
    }


    public void FinishChoosingSkin()
    {
        PlayClick();
        if (onMainScreenB4SkinSelect)
            ChangeToMain();
        else
            ChangeToStartGame();
    }

    public void ExitGame()
    {
        GetTree().Quit();
    }


    public void SelectPolumaraton()
    {
        PlayClick();
        rl = Autoload.RunLength.Polumaraton;
        maraSprite.Animation = "ne";
        poluSprite.Animation = "da";
        endSprite.Animation = "ne";
    }
    public void SelectMaraton()
    {
        PlayClick();
        rl = Autoload.RunLength.Maraton;
        maraSprite.Animation = "da";
        poluSprite.Animation = "ne";
        endSprite.Animation = "ne";
    }
    public void SelectEndless()
    {
        PlayClick();
        rl = Autoload.RunLength.Endless;
        maraSprite.Animation = "ne";
        poluSprite.Animation = "ne";
        endSprite.Animation = "da";
    }


    public override void _Process(double delta)
	{

	}
}
