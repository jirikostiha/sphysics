using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.CelestialMechanics;

/// <summary>Orbital period</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Orbital_period">wikipedia</a></remarks>
public static class OrbitalPeriod
{
    /// <summary>Small body orbiting a central body</summary>
    public static N FromSemiMajorAxis<N>(N mass, N semiMajorAxis, N gravitationalConstant)
        where N : ITrigonometricFunctions<N>, IRootFunctions<N>
        =>
        N.CreateTruncating(2) * N.Pi * N.Sqrt(semiMajorAxis * semiMajorAxis * semiMajorAxis / (gravitationalConstant * mass));

    /// <summary> Two bodies orbiting each other, Kepler's third law <c>2 * pi * sqrt(a^3 / (G * (m1 + m2)))</c>. </summary>
    /// <param name="mass1"> Mass of the first body. </param>
    /// <param name="mass2"> Mass of the second body. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the relative orbit. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static N FromSemiMajorAxis<N>(N mass1, N mass2, N semiMajorAxis, N gravitationalConstant)
        where N : ITrigonometricFunctions<N>, IRootFunctions<N>
        =>
        FromSemiMajorAxis(mass1 + mass2, semiMajorAxis, gravitationalConstant);

    /// <summary>
    /// Synodic period of two bodies orbiting the same central body in the same sense, the time between their
    /// alignments with it, <c>1 / |1 / T1 - 1 / T2|</c>.
    /// </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Orbital_period#Synodic_period">wikipedia</a>.
    /// Equal periods never realign, the result is infinite for a floating point type.
    /// </remarks>
    /// <param name="period1"> Orbital period of the first body. </param>
    /// <param name="period2"> Orbital period of the second body. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Synodic<N>(N period1, N period2)
        where N : INumberBase<N>
        =>
        N.One / N.Abs((N.One / period1) - (N.One / period2));
}
