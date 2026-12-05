using Godot;
using System;

public partial class CutsceneManager : Node
{
	public static CutsceneManager Instance { get; private set; } //singleton haha

    public override void _Ready()
    {
        Instance = this;
    }
}
