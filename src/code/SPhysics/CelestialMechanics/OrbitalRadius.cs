using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry2D;
using SMath.Geometry3D;

namespace SPhysics.CelestialMechanics;

/// <summary> Orbital radius, the distance of a body on its orbit from the central body. </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Kepler_orbit#Orbit_equation">wikipedia</a></remarks>
public static class OrbitalRadius
{
    /// <summary> From the true anomaly, the orbit equation <c>r = p / (1 + e * cos(v))</c>. </summary>
    /// <remarks> Holds on every conic orbit; a hyperbolic one reaches only the true anomalies where the denominator is positive. </remarks>
    /// <param name="semiLatusRectum"> Semi-latus rectum of the orbit, see <see cref="SemiLatusRectum"/>. </param>
    /// <param name="eccentricity"> Orbital eccentricity. </param>
    /// <param name="trueAnomaly"> True anomaly in radians. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromTrueAnomaly<N>(N semiLatusRectum, N eccentricity, N trueAnomaly)
        where N : ITrigonometricFunctions<N>
        =>
        Conic.FocalDistance.FromPolarAngle(semiLatusRectum, eccentricity, trueAnomaly);

    /// <summary> From the eccentric anomaly, <c>r = a * (1 - e * cos(E))</c>. </summary>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <param name="eccentricAnomaly"> Eccentric anomaly in radians. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromEccentricAnomaly<N>(N semiMajorAxis, N eccentricity, N eccentricAnomaly)
        where N : ITrigonometricFunctions<N>
        =>
        Ellipse.FocalDistance.FromParametricAngle(semiMajorAxis, eccentricity, eccentricAnomaly);

    /// <summary> Innermost stable circular orbit around a non-rotating black hole, <c>6 * G * M / c^2</c>, three Schwarzschild radii. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Innermost_stable_circular_orbit">wikipedia</a>.
    /// General relativity: no circular orbit within is stable, the inner edge of an accretion disc.
    /// </remarks>
    /// <param name="mass"> Mass of the central body. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    /// <param name="speedOfLight"> Speed of light, in the real world <see cref="SpeedOfLight.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N InnermostStable<N>(N mass, N gravitationalConstant, N speedOfLight)
        where N : INumberBase<N>
        =>
        N.CreateTruncating(3) * Sphere.Region.Radius.Schwarzschild(mass, gravitationalConstant, speedOfLight);

    /// <summary> Photon sphere of a non-rotating black hole, the only, unstable, circular orbit of light, <c>3 * G * M / c^2</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Photon_sphere">wikipedia</a></remarks>
    /// <param name="mass"> Mass of the central body. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    /// <param name="speedOfLight"> Speed of light, in the real world <see cref="SpeedOfLight.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N PhotonSphere<N>(N mass, N gravitationalConstant, N speedOfLight)
        where N : INumberBase<N>
        =>
        N.CreateTruncating(3) * Sphere.Region.Radius.Schwarzschild(mass, gravitationalConstant, speedOfLight) / N.CreateTruncating(2);
}
