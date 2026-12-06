using Godot;

using System;


public partial class EnvironmentSegment : Node3D
{
    //sva logika je u enviormentu
    private Player player;
    public float localSpeed;
    private const float speedKoeficient = 3.2f;
    const int duzinaSegmenta = 40;

    Random r;

    public override void _PhysicsProcess(double delta) //samo ga pomeraj
    {
        //Position = new Vector3(Position.X - localSpeed * (float)delta * 0.75f, 0,0);
        Translate(new Vector3(0, 0, -localSpeed * (float)delta) * speedKoeficient);
        if (Position.X < -duzinaSegmenta)
        {
            (GetParent() as Environment).InstantiateNewSegment(Position.X + duzinaSegmenta);
            QueueFree();
            
        }

    }

}