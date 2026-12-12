using System.Numerics;

namespace Meitou.Data.World;

/// <summary>
/// One of the sky's two planets as a frame draws it: <paramref name="Towards"/> the unit direction of its centre from the camera (the sky frame:
/// x east, y up, z south, as <see cref="SkyClock.SunDirection"/>), <paramref name="SinRadius"/> the sine of its angular radius and
/// <paramref name="Spin"/> its turn about its own y axis in radians.
/// </summary>
public readonly record struct PlanetPlacement(Vector3 Towards, float SinRadius, float Spin)
{
    /// <summary>
    /// The angular radius in radians.
    /// </summary>
    public float AngularRadius => MathF.Asin(Math.Clamp(SinRadius, 0, 1));

    /// <summary>
    /// Whether the placement can be drawn: a finite unit direction and a radius between 0 and a hemisphere.
    /// </summary>
    public bool IsValid => float.IsFinite(Towards.X) && float.IsFinite(Towards.Y) && float.IsFinite(Towards.Z)
        && MathF.Abs(Towards.LengthSquared() - 1) < 1e-3f && SinRadius is >= 0 and <= 1 && float.IsFinite(Spin);
}

/// <summary>
/// A sky a code mod places in place of the game's (docs/modding.md "Sky"): the unit direction towards the sun in the sky frame
/// (<paramref name="Sun"/>), the share of the sun's disc not hidden by a body (<paramref name="SunVisible"/>, 0..1: it scales the sun's light on
/// the land) and the two planets (<paramref name="Planets"/>, the game's Moon then Moon2, in <see cref="SkyPlanet.All"/>'s order).
/// Engine API, not in the original.
/// </summary>
public sealed record SkyPlacement(Vector3 Sun, float SunVisible, IReadOnlyList<PlanetPlacement> Planets)
{
    /// <summary>
    /// Whether the sky can be drawn: a finite unit sun, a visibility in 0..1 and exactly two valid planets.
    /// </summary>
    public bool IsValid => float.IsFinite(Sun.X) && float.IsFinite(Sun.Y) && float.IsFinite(Sun.Z) && MathF.Abs(Sun.LengthSquared() - 1) < 1e-3f
        && SunVisible is >= 0 and <= 1 && Planets is { Count: 2 } && Planets[0].IsValid && Planets[1].IsValid;
}
