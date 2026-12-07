using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.CelestialMechanics;

/// <summary>
/// Binary mass function, the mass the radial velocity of one body of a binary reveals about its unseen companion,
/// <c>f = (m2 * sin(i))^3 / (m1 + m2)^2</c>.
/// </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Binary_mass_function">wikipedia</a>.
/// A lower limit of the mass of the companion, reached when it is far heavier than the observed body and the orbit is seen edge on.
/// </remarks>
public static class MassFunction
{
    /// <summary> From the radial velocity curve of the observed body, <c>f = (1 - e^2)^(3/2) * P * K^3 / (2 * pi * G)</c>. </summary>
    /// <param name="orbitalPeriod"> Orbital period of the binary. </param>
    /// <param name="radialVelocityAmplitude"> Semi-amplitude K of the radial velocity of the observed body. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromRadialVelocity<N>(N orbitalPeriod, N radialVelocityAmplitude, N eccentricity, N gravitationalConstant)
        where N : IRootFunctions<N>, IFloatingPointConstants<N>
    {
        N circularity = N.One - eccentricity * eccentricity;
        return circularity * N.Sqrt(circularity) * orbitalPeriod * radialVelocityAmplitude * radialVelocityAmplitude * radialVelocityAmplitude
            / (N.Tau * gravitationalConstant);
    }

    /// <summary> From the masses and the inclination, <c>f = (m2 * sin(i))^3 / (m1 + m2)^2</c>. </summary>
    /// <param name="observedMass"> Mass m1 of the body whose radial velocity is observed. </param>
    /// <param name="companionMass"> Mass m2 of the unseen companion. </param>
    /// <param name="inclination"> Inclination of the orbit to the plane of the sky in radians, pi/2 seen edge on. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMasses<N>(N observedMass, N companionMass, N inclination)
        where N : ITrigonometricFunctions<N>
    {
        N projected = companionMass * N.Sin(inclination);
        N total = observedMass + companionMass;
        return projected * projected * projected / (total * total);
    }
}
