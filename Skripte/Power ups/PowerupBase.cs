using Godot;
using System;

[GlobalClass]
public partial class PowerupBase: Resource
{
    [Export] public string DisplayName;
    [Export] public string Description;
    [Export] public Texture2D Icon;

    [Export] public int currentLevel = 0;
    [Export] public int maxLevel = 3;
    public PowerupIcon guiIcon;
}
