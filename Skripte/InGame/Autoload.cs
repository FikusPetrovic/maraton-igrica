using Godot;
using System;

public partial class Autoload : Node //singleton
{
    public static Autoload Instance { get; private set; }
    public string SkinPath;
    public string Nickname;
    public int runTimeSeconds = 0;
    public int highscorepolu = 0;
    public int highscorefull = 0;
    public int highscoreendl = 0;


    private const string SavePath = "user://save.cfg";

    public enum RunLength
    {
        Polumaraton,
        Maraton,
        Endless
    }
    public RunLength runLength;

    public enum Area
    {
        Centar,
        NBG,
        Kalis,
        Sajam
    }
    public Area currentArea;


    public override void _Ready()
    {
        Instance = this;
    }

    public void SaveProgress()
    {
        var config = new ConfigFile();
        config.SetValue("highscores", "highscorepolu", highscorepolu);
        config.SetValue("highscores", "highscorefull", highscorefull);
        config.SetValue("highscores", "highscoreendl", highscoreendl);
        config.SetValue("player", "SkinPath", SkinPath ?? "");

        Error err = config.Save(SavePath);
        if (err != Error.Ok)
            GD.PushError($"Failed to save progress: {err}"); 
        
    }

    public void LoadProgress()
    {
        var config = new ConfigFile();
        if (config.Load(SavePath) != Error.Ok)
            return;
        GD.Print($"read to {ProjectSettings.GlobalizePath(SavePath)} with status: {config.Load(SavePath)}");

        highscorepolu = (int)config.GetValue("highscores", "highscorepolu", 0);
        highscorefull = (int)config.GetValue("highscores", "highscorefull", 0);
        highscoreendl = (int)config.GetValue("highscores", "highscoreendl", 0);
        SkinPath = (string)config.GetValue("player", "SkinPath", "");
    }
}
