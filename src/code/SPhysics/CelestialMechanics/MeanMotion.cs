using System.Numerics;

namespace SPhysics.CelestialMechanics;

/// <summary>Mean motion</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Mean_motion">wikipedia</a></remarks>
public static class MeanMotion
{
    /// <summary> Mean motion of two bodies orbiting each other, <c>sqrt(G * (m1 + m2) / |a|^3)</c>. </summary>
    /// <remarks> On a hyperbolic orbit, whose semi-major axis is negative, the rate of the hyperbolic mean anomaly. </remarks>
    /// <param name="mass1"> Mass of the first body. </param>
    /// <param name="mass2"> Mass of the second body. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the relative orbit. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static N FromSemiMajorAxis<N>(N mass1, N mass2, N semiMajorAxis, N gravitationalConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(gravitationalConstant * (mass1 + mass2)) / (N.Abs(semiMajorAxis) * N.Sqrt(N.Abs(semiMajorAxis)));

    /// <summary> Mean motion of a body of the orbital period, <c>2 * pi / T</c>. </summary>
    public static N FromOrbitalPeriod<N>(N orbitalPeriod)
        where N : ITrigonometricFunctions<N>
        =>
        N.CreateTruncating(2) * N.Pi / orbitalPeriod;
}
