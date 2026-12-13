using Godot; using MaratonIgrica.Skripte; using System; using System.Linq;  public partial class Environment : Node {     private Player player;     Random r;      [ExportGroup("Centar")]     [Export] private PackedScene[] centarWalls;     [Export] private PackedScene centarPut;     [ExportGroup("Nbg")]     [Export] private PackedScene[] nbgWalls;     [Export] private PackedScene nbgPut;     [Export] private PackedScene[] nbgDecorations;     [ExportGroup("Kalis")]     [Export] private PackedScene[] kalisWalls;     [Export] private PackedScene kalisReka;     [Export] private PackedScene kalisPut;     [Export] private PackedScene kalisPutNeReka;     [ExportGroup("Sajam")]     [Export] private PackedScene[] sajamOgrade;     [Export] private PackedScene sajamPodzemni;     [Export] private PackedScene sajamPut;      private PackedScene[] allWalls;     private PackedScene[] allPuts;      const int duzinaSegmenta = 50; //izmeni i u segment skripti     const int brojSegmentaOdjednom = 3;      private bool moveFloorUp = false;      //model pool neki      public override void _Ready()     {         r = new Random();         player = GetParent().FindChild("Player") as Player;         allWalls = kalisWalls.Concat(centarWalls).Concat(nbgWalls).ToArray(); //dodaj i sajam         allPuts = new PackedScene[] {centarPut};          player.GlobalSpeedChanged += GlobalSpeedChange;         GlobalSpeedChange(player.globalSpeed);          ResetMap();     }      private void ResetMap()
    {
        foreach (var item in GetChildren())
        {
            item.QueueFree();
        }
        for (int i = 0; i <= brojSegmentaOdjednom; i++)         {             InstantiateNewSegment(-duzinaSegmenta * i);         }
        moveFloorUp = !moveFloorUp;
    }      private void GlobalSpeedChange(float newSpeed)     {         foreach(EnvironmentSegment segment in GetChildren())         {             segment.localSpeed = newSpeed;         }     }      public void InstantiateNewSegment(float xOffset)     {         EnvironmentSegment wholeSeg = new EnvironmentSegment
        {
            Position = new Vector3(duzinaSegmenta * brojSegmentaOdjednom + xOffset, 0, 0),
            RotationDegrees = new Vector3(0, -90, 0),
            Scale = new Vector3(1f, 1f, 1f)
        };         wholeSeg.duzinaSegmenta = duzinaSegmenta;         AddChild(wholeSeg);         if (Autoload.Instance.runLength == Autoload.RunLength.Endless)
        {
            var p = allPuts[r.Next(allPuts.Count())].Instantiate() as Node3D;
            p.Scale = new Vector3(1, 1, 1.1f);
            if (moveFloorUp)
            {
                p.Position = new Vector3(p.Position.X+0.01f, p.Position.Y + 0.01f, p.Position.Z);
                moveFloorUp = false;
            }
            else
                moveFloorUp = true;
            var w = allWalls[r.Next(allWalls.Count())].Instantiate() as Node3D;
            var w2 = allWalls[r.Next(allWalls.Count())].Instantiate() as Node3D;
            w2.Scale = new Vector3(-1, 1, 1);
            wholeSeg.AddChild(p);
            wholeSeg.AddChild(w);
            wholeSeg.AddChild(w2);
        }         else switch (Autoload.Instance.currentArea)
        {
            case Autoload.Area.Kalis:
                    {
                        var p = kalisPut.Instantiate() as Node3D;
                        p.Scale = new Vector3(1, 1, 1.1f);
                        if (moveFloorUp)
                        {
                            p.Position = new Vector3(p.Position.X + 0.01f, p.Position.Y + 0.01f, p.Position.Z);
                            moveFloorUp = false;
                        }
                        else
                            moveFloorUp = true;
                        var w = kalisWalls[r.Next(kalisWalls.Count())].Instantiate() as Node3D;
                        w.Position = new Vector3(5, 0, 0);
                    var reka = kalisReka.Instantiate() as Node3D;
                    wholeSeg.AddChild(p);
                    wholeSeg.AddChild(w);
                    wholeSeg.AddChild(reka);
                    break;
                }
            case Autoload.Area.NBG:
                { 
                    var p = nbgPut.Instantiate() as Node3D;
                        p.Scale = new Vector3(1, 1, 1.1f);
                        if (moveFloorUp)
                        {
                            p.Position = new Vector3(p.Position.X + 0.01f, p.Position.Y + 0.01f, p.Position.Z);
                            moveFloorUp = false;
                        }
                        else
                            moveFloorUp = true;
                        var w = nbgWalls[r.Next(nbgWalls.Count())].Instantiate() as Node3D;
                    var w2 = nbgWalls[r.Next(nbgWalls.Count())].Instantiate() as Node3D;
                        w2.Scale = new Vector3(-1, 1, 1);
                        foreach ( var t in nbgDecorations )
                    {
                        if (r.Next(3) == 0)
                        {
                            wholeSeg.AddChild(t.Instantiate());
                            var a = t.Instantiate() as Node3D;
                                a.Scale = new Vector3(-1, 1, 1);
                                wholeSeg.AddChild(a);
                        }
                    }    
                    wholeSeg.AddChild(p);
                    wholeSeg.AddChild(w);
                    wholeSeg.AddChild(w2);
                    break;
                }
            case Autoload.Area.Centar:
                {
                    var p = centarPut.Instantiate() as Node3D;
                        p.Scale = new Vector3(1, 1, 1.1f);
                        if (moveFloorUp)
                        {
                            p.Position = new Vector3(p.Position.X + 0.01f, p.Position.Y + 0.01f, p.Position.Z);
                            moveFloorUp = false;
                        }
                        else
                            moveFloorUp = true;
                        var w = centarWalls[r.Next(centarWalls.Count())].Instantiate() as Node3D;
                    var w2 = centarWalls[r.Next(centarWalls.Count())].Instantiate() as Node3D;

                    w2.RotationDegrees = new Vector3(0, 180, 0); //zbog leskovackog..
                    wholeSeg.AddChild(p);
                    wholeSeg.AddChild(w);
                    wholeSeg.AddChild(w2);
                    break;
                    }
            case Autoload.Area.Sajam: //BROKEN :(
                    {
                        var p = sajamPut.Instantiate() as Node3D;
                        p.Scale = new Vector3(1, 1, 1.1f);
                        if (moveFloorUp)
                        {
                            p.Position = new Vector3(p.Position.X + 0.01f, p.Position.Y + 0.01f, p.Position.Z);
                            moveFloorUp = false;
                        }
                        else
                            moveFloorUp = true;
                        foreach (var t in sajamOgrade)
                        {
                            wholeSeg.AddChild(t.Instantiate() as Node3D);
                        }
                        wholeSeg.AddChild(p);
                        break;
                    }
            }          GlobalSpeedChange(player.globalSpeed);         UnshadeModels.SetUnshaded(wholeSeg);

        //var sg = putPrefab.Instantiate();
    } } 