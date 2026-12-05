using Godot;

using System;


public partial class EnvironmentSegment : MeshInstance3D
{
    //sva logika je u enviormentu
    private Player player;
    public float localSpeed;
    Random r;

    public override void _PhysicsProcess(double delta) //samo ga pomeraj
    {
        //Position = new Vector3(Position.X - localSpeed * (float)delta * 0.75f, 0,0);
        Translate(new Vector3(0, 0, localSpeed * (float)delta));
        if (Position.X < -8)
        {
            (GetParent() as Environment).InstantiateNewSegment(Position.X + 8);
            QueueFree();
            
        }

    }

}