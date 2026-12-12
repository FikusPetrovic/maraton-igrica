using Godot;
using System;

[GlobalClass]
public partial class Pistaljka : PowerupBase
{
    public static float[] strafeMultiplier = [1, 1, 1];
    public static float[] distanceMultiplier = [38, 34, 30];
    public static float[] cooldown = [10, 7.5f, 5];

    public float GetAdequateCooldown()
    {
        return cooldown[currentLevel-1];
    }

}
