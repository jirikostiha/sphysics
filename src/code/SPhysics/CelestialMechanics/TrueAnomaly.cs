using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry2D;

namespace SPhysics.CelestialMechanics;

/// <summary>
/// True anomaly
///   is the angle between the direction of periapsis and the current position of the body.
/// </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/True_anomaly">wikipedia</a></remarks>
public static class TrueAnomaly
{
    /// <summary>True anomaly from the eccentric anomaly, <c>tan(v/2) = sqrt((1+e)/(1-e)) * tan(E/2)</c>.</summary>
    /// <remarks>
    /// The polar angle of the point of the ellipse seen from its focus, see <see cref="Ellipse.PolarAngle"/>.
    /// The result follows the eccentric anomaly continuously and stays within pi of it, so it keeps the number of whole turns,
    /// as <see cref="EccentricAnomaly.FromMeanAnomaly{N}"/> does.
    /// </remarks>
    /// <typeparam name="N"> Number type </typeparam>
    /// <param name="eccentricAnomaly"> Eccentric anomaly in radians. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <returns> True anomaly in radians, in the same turn as the eccentric anomaly. </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromEccentricAnomaly<N>(N eccentricAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
        =>
        Ellipse.PolarAngle.FromParametricAngle(eccentricity, eccentricAnomaly);

    /// <summary> True anomaly from the mean anomaly, through the eccentric anomaly of Kepler's equation. </summary>
    /// <remarks> Combines <see cref="EccentricAnomaly.FromMeanAnomaly{N}"/> and <see cref="FromEccentricAnomaly{N}"/>. </remarks>
    /// <typeparam name="N"> Number type </typeparam>
    /// <param name="meanAnomaly"> Mean anomaly in radians. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <returns> True anomaly in radians, in the same turn as the mean anomaly. </returns>
    public static N FromMeanAnomaly<N>(N meanAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
        =>
        FromEccentricAnomaly(EccentricAnomaly.FromMeanAnomaly(meanAnomaly, eccentricity), eccentricity);

    /// <summary> True anomaly on a hyperbolic orbit from the hyperbolic anomaly, <c>tan(v/2) = sqrt((e + 1) / (e - 1)) * tanh(H/2)</c>. </summary>
    /// <remarks> The polar angle of the point of the hyperbola seen from its focus, see <see cref="Hyperbola.PolarAngle"/>. </remarks>
    /// <param name="hyperbolicAnomaly"> Hyperbolic anomaly, see <see cref="HyperbolicAnomaly"/>. </param>
    /// <param name="eccentricity"> Orbital eccentricity, e &gt; 1. </param>
    /// <returns> True anomaly in radians, between the asymptotes, see <see cref="Asymptote{N}"/>. </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromHyperbolicAnomaly<N>(N hyperbolicAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
        =>
        Hyperbola.PolarAngle.FromParametricAngle(eccentricity, hyperbolicAnomaly);

    /// <summary> True anomaly on a parabolic orbit from the parabolic anomaly, <c>v = 2 * atan(D)</c>. </summary>
    /// <param name="parabolicAnomaly"> Parabolic anomaly, see <see cref="ParabolicAnomaly"/>. </param>
    /// <returns> True anomaly in radians, in (-pi, pi). </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromParabolicAnomaly<N>(N parabolicAnomaly)
        where N : ITrigonometricFunctions<N>
        =>
        N.CreateTruncating(2) * N.Atan(parabolicAnomaly);

    /// <summary> True anomaly of the asymptote of a hyperbolic orbit, <c>acos(-1/e)</c>, the limit the body approaches far away. </summary>
    /// <remarks> See <see cref="Hyperbola.Asymptote.PolarAngle"/>; the body arrives from the negative one and leaves along the positive one. </remarks>
    /// <param name="eccentricity"> Orbital eccentricity, e &gt; 1. </param>
    /// <returns> True anomaly in radians, in (pi/2, pi). </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Asymptote<N>(N eccentricity)
        where N : ITrigonometricFunctions<N>
        =>
        Hyperbola.Asymptote.PolarAngle.FromEccentricity(eccentricity);
}
