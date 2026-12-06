using Godot;
using System;

[GlobalClass]
public partial class Adrenalin : PowerupBase
{
    private float[] speedboost = [.7f, 1.1f, 1.5f];
    

    public float GetAdequateBoost()
    {
        return speedboost[currentLevel-1];
    }
}
