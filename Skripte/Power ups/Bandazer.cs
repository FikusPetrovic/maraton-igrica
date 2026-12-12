using Godot;
using System;

[GlobalClass]
public partial class Bandazer : PowerupBase
{
    public static float[] speedUponCrashMultiplier = [0.9f, 0.9f, 0.9f];
    public static float[] cooldown = [30f, 25f, 20f];
}
