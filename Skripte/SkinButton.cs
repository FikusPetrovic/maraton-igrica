using Godot;
using System;

public partial class SkinButton : Button
{
	[Export] public string skinPath;

    public override void _Ready()
    {
        Pressed += SelectSkin;
    }

    public void SelectSkin()
    {
        (GetParent().GetParent() as MainMenuGUI).SelectSkin(skinPath);
    }
}
