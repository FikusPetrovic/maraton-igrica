using Godot;
using System;

public partial class Autoload : Node //singleton
{
    public static Autoload Instance { get; private set; }
    public string SkinPath;
    public string Nickname;

    public enum RunLength
    {
        Polumaraton,
        Maraton,
        Endless
    }
    public RunLength runLength;


    public override void _Ready()
    {
        Instance = this;
    }
}
