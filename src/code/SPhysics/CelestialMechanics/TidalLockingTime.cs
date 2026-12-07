using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.CelestialMechanics;

/// <summary> Tidal locking time, the time the tides of a primary body take to despin a satellite to a synchronous rotation. </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Tidal_locking#Timescale">wikipedia</a></remarks>
public static class TidalLockingTime
{
    /// <summary> From the initial spin rate, Gladman et al. (1996), <c>t = omega * a^6 * I * Q / (3 * G * m_p^2 * k2 * R^5)</c>. </summary>
    /// <remarks>
    /// An order of magnitude estimate: Q, k2 and the initial spin are poorly known, and the semi-major axis may have changed
    /// since. The Moon has k2 / Q = 0.0011; a rough estimate takes Q = 100 and k2 from <see cref="SphereRegionPhysics.LoveNumberFormulas"/>.
    /// Evaluated as <c>(omega * I / m_p) * (Q / (3 * k2)) * (a * (a / R)^5 / (G * m_p))</c>, so that neither the sixth power
    /// of the distance nor the square of the primary mass leaves the range of a single precision float.
    /// </remarks>
    /// <param name="spinRate"> Initial angular velocity of the rotation of the satellite. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit of the satellite. </param>
    /// <param name="momentOfInertia"> Moment of inertia of the satellite, about 0.4 * m * R^2 for a uniform ball. </param>
    /// <param name="dissipationFactor"> Tidal dissipation function Q of the satellite. </param>
    /// <param name="loveNumber"> Tidal Love number k2 of the satellite. </param>
    /// <param name="radius"> Mean radius of the satellite. </param>
    /// <param name="primaryMass"> Mass of the primary body. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromSpinRate<N>(
        N spinRate, N semiMajorAxis, N momentOfInertia, N dissipationFactor, N loveNumber, N radius, N primaryMass, N gravitationalConstant)
        where N : INumberBase<N>
    {
        N ratio = semiMajorAxis / radius;
        N squaredRatio = ratio * ratio;
        return (spinRate * momentOfInertia / primaryMass)
            * (dissipationFactor / (N.CreateTruncating(3) * loveNumber))
            * (semiMajorAxis * squaredRatio * squaredRatio * ratio / (gravitationalConstant * primaryMass));
    }
}
