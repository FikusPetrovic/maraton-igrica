using Godot;
using System;

public partial class Environment : Node
{
    private Player player;
    [Export] public PackedScene segmentPrefab;
    Random r;

    public override void _Ready()
    {
        r = new Random();
        player = GetParent().FindChild("Player") as Player;

        player.GlobalSpeedChanged += GlobalSpeedChange;
        GlobalSpeedChange(player.globalSpeed);

        for (int i = 0; i < 6; i++)
        {
            InstantiateNewSegment(-10*i);
        }
    }


    private void GlobalSpeedChange(float newSpeed)
    {
        foreach(EnvironmentSegment segment in GetChildren())
        {
            segment.localSpeed = newSpeed;
        }
    }

    public void InstantiateNewSegment(float xOffset)
    {
        var sg = segmentPrefab.Instantiate();
        (sg as Node3D).Position = new Vector3(50 + xOffset, 0, 0);
        AddChild(sg);
        GlobalSpeedChange(player.globalSpeed);
    }
}
