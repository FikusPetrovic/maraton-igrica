using Godot;
using System;
using System.Runtime.InteropServices.JavaScript;

public partial class NpcSpawner : Node
{
	[Export] public PackedScene npcPrefab;
	public static NpcSpawner Instance; //OPET SINGLETON
	public int wantedNPCS = 20;
	private Random r = new Random();
	private Timer respawnTimer;

	private const int widthOfLane = 7;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        respawnTimer = FindChild("Timer") as Timer;
		respawnTimer.Timeout += TrySpawning;
		PopulateAtStart();
        Instance = this;
        Player.instance.StopNPCS += StartStopAI;
    }	


	private void PopulateAtStart()
	{
        int tryAmount = wantedNPCS/2;
        for (int i = 0; i < tryAmount; i++)
        {
            var npc = npcPrefab.Instantiate();
            (npc as Npc).widthOfLane = widthOfLane;
            (npc as Node3D).Position = new Vector3(r.Next(35), 1, r.Next(widthOfLane * 2 + 1) - widthOfLane);
            AddChild(npc);
        }
    }

	public void Pistaljka()
	{
        foreach (var npc in GetChildren())         {
			if (npc.GetType() == typeof(Npc))
				(npc as Npc).Pistaljka();         }
    }


	public void TrySpawning()
	{
		int tryAmount = r.Next(wantedNPCS/5)+3;
		for (int i = 0; i < tryAmount; i++)
		{
			if (GetChildCount() < wantedNPCS)
			{
				SpawnNpc();
            }
		}
    }

	private void SpawnNpc()
	{
        var npc = npcPrefab.Instantiate();
        (npc as Node3D).Position = new Vector3(40 + r.Next(11), 1, r.Next(widthOfLane * 2 + 1) - widthOfLane);
        AddChild(npc);
        (npc as Npc).widthOfLane = widthOfLane;
        (npc as Npc).IzracunajTargetOwnSpeed();
    }

	private void StartStopAI(bool stop)
	{
        ProcessMode = stop ? ProcessModeEnum.Disabled : ProcessModeEnum.Inherit;
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
}
