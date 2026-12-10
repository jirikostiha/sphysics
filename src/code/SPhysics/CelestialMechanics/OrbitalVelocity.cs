using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry2D;

namespace SPhysics.CelestialMechanics;

/// <summary>Orbital speed of a small body around a central body.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Orbital_speed">wikipedia</a></remarks>
public static class OrbitalVelocity
{
    /// <summary>Speed on a circular orbit, sqrt(G * M / r).</summary>
    /// <param name="mass"> Mass of the central body. </param>
    /// <param name="distance"> Radius of the orbit. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Circular<N>(N mass, N distance, N gravitationalConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(gravitationalConstant * mass / distance);

    /// <summary>Speed at a distance on an elliptic orbit, the vis-viva equation sqrt(G * M * (2 / r - 1 / a)).</summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Vis-viva_equation">wikipedia</a></remarks>
    /// <param name="mass"> Mass of the central body. </param>
    /// <param name="distance"> Current distance from the central body. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N VisViva<N>(N mass, N distance, N semiMajorAxis, N gravitationalConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(gravitationalConstant * mass * (N.CreateTruncating(2) / distance - N.One / semiMajorAxis));

    /// <summary> Speed at the pericenter, the highest on the orbit, <c>sqrt(G * M / a * (1 + e) / (1 - e))</c>. </summary>
    /// <remarks> Holds on a hyperbolic orbit too, whose semi-major axis is negative. </remarks>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    /// <param name="eccentricity"> Orbital eccentricity. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Pericenter<N>(N mass, N semiMajorAxis, N eccentricity, N gravitationalConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(gravitationalConstant * mass / semiMajorAxis * (N.One + eccentricity) / (N.One - eccentricity));

    /// <summary> Speed at the apocenter, the lowest on the orbit, <c>sqrt(G * M / a * (1 - e) / (1 + e))</c>. </summary>
    /// <remarks> Only an elliptic orbit, 0 &lt;= e &lt; 1, has one. </remarks>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    /// <param name="eccentricity"> Orbital eccentricity. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Apocenter<N>(N mass, N semiMajorAxis, N eccentricity, N gravitationalConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(gravitationalConstant * mass / semiMajorAxis * (N.One - eccentricity) / (N.One + eccentricity));

    /// <summary> Radial component of the velocity, along the radius away from the central body, <c>sqrt(G * M / p) * e * sin(v)</c>. </summary>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="semiLatusRectum"> Semi-latus rectum of the orbit, see <see cref="SemiLatusRectum"/>. </param>
    /// <param name="eccentricity"> Orbital eccentricity. </param>
    /// <param name="trueAnomaly"> True anomaly in radians. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Radial<N>(N mass, N semiLatusRectum, N eccentricity, N trueAnomaly, N gravitationalConstant)
        where N : IRootFunctions<N>, ITrigonometricFunctions<N>
        =>
        N.Sqrt(gravitationalConstant * mass / semiLatusRectum) * eccentricity * N.Sin(trueAnomaly);

    /// <summary> Transverse component of the velocity, perpendicular to the radius in the sense of the motion, <c>sqrt(G * M / p) * (1 + e * cos(v))</c>. </summary>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="semiLatusRectum"> Semi-latus rectum of the orbit, see <see cref="SemiLatusRectum"/>. </param>
    /// <param name="eccentricity"> Orbital eccentricity. </param>
    /// <param name="trueAnomaly"> True anomaly in radians. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Transverse<N>(N mass, N semiLatusRectum, N eccentricity, N trueAnomaly, N gravitationalConstant)
        where N : IRootFunctions<N>, ITrigonometricFunctions<N>
        =>
        N.Sqrt(gravitationalConstant * mass / semiLatusRectum) * (N.One + eccentricity * N.Cos(trueAnomaly));

    /// <summary>Perifocal velocity on the orbit from the eccentric anomaly, sqrt(G * M / a) / (1 - e * cos(E)) * (-sin(E), sqrt(1 - e^2) * cos(E)).</summary>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <param name="eccentricAnomaly"> Eccentric anomaly in radians, see <see cref="EccentricAnomaly.FromMeanAnomaly{N}"/>. </param>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static (N X, N Y) FromEccentricAnomaly<N>(N semiMajorAxis, N eccentricity, N eccentricAnomaly, N mass, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        (N sin, N cos) = N.SinCos(eccentricAnomaly);
        N speed = OrbitalVelocity.Circular(mass, semiMajorAxis, gravitationalConstant) / (N.One - eccentricity * cos);
        return (-speed * sin, speed * Ellipse.AxisRatio.FromEccentricity(eccentricity) * cos);
    }
}
