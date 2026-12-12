using Godot;
using System;

[GlobalClass]
public partial class Adrenalin : PowerupBase
{
    private float[] speedboost = [.9f, 1.4f, 2f];
    

    public float GetAdequateBoost()
    {
        return speedboost[currentLevel-1];
    }
}
