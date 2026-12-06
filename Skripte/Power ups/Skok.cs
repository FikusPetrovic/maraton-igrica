using Godot;
using System;

[GlobalClass]
public partial class Skok : PowerupBase
{
    private float[] speedboost = [2, 3, 4];
   
    public float GetAdequateBoost()
    {
        return speedboost[currentLevel-1];
    }
}
