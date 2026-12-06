using Godot;
using System;

[GlobalClass]
public partial class Pistaljka : PowerupBase
{
    public static float[] strafeMultiplier = [1, 1, 1];
    public static float[] distanceMultiplier = [38, 34, 30];
    public static float[] cooldown = [15, 12, 10];
}
