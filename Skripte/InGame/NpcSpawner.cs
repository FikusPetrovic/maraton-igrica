using Godot;
using System;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;

public partial class NpcSpawner : Node
{
	[Export] public PackedScene npcPrefab;
	public static NpcSpawner Instance; //OPET SINGLETON
	public int wantedNPCS = 40;
	private Random r = new Random();
	private Timer respawnTimer;

	private const int widthOfLane = 7;

	[Export] public PackedScene[] npcSkins;


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
        respawnTimer = FindChild("Timer") as Timer;
		respawnTimer.Timeout += TrySpawning;
		PopulateAtStart();
        Instance = this;
    }	


	private void PopulateAtStart()
	{
        int tryAmount = wantedNPCS/2;
        for (int i = 0; i < tryAmount; i++)
        {
            var npc = npcPrefab.Instantiate();
            (npc as Npc).widthOfLane = widthOfLane;
			while (true)
            {
                (npc as Node3D).Position = new Vector3(r.Next(50), 1, r.Next(widthOfLane * 2 + 1) - widthOfLane);
				if ((npc as Node3D).Position.X > 5 || Math.Abs((npc as Node3D).Position.Z) > 2)
					break;
			}
            AddChild(npc);
            (npc as Npc).SetupSkinmodel(npcSkins[r.Next(npcSkins.Count())]);
        }
    }

	public void Pistaljka(int level)
	{
        foreach (var npc in GetChildren())         {
			if (npc.GetType() == typeof(Npc))
				(npc as Npc).DoPistaljka(level);         }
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
        (npc as Node3D).Position = new Vector3(60 + r.Next(20), 1, r.Next(widthOfLane * 2 + 1) - widthOfLane);
        AddChild(npc);
        (npc as Npc).widthOfLane = widthOfLane;
        (npc as Npc).IzracunajTargetOwnSpeed();
		(npc as Npc).SetupSkinmodel(npcSkins[r.Next(npcSkins.Count())]);
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
}
