using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;

public partial class LeaderboardFilterButton : Button
{
	[Export] public string filter;

	public override void _Ready()
	{
		Pressed += Click;
	}

	
	public void Click()
	{
		(GetParent() as Leaderboard).ChangeFilter(filter);
	}
}
