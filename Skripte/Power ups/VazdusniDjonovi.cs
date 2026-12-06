using Godot;
using System;

[GlobalClass]
public partial class VazdusniDjonovi : PowerupBase
{
    public static float[] accelerationBoost = [-.02f, -.04f, -.06f];
    public static float[] maxSpeedBoost = [2, 4, 6];
}
