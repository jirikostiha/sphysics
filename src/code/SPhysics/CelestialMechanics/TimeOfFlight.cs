using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.CelestialMechanics;

/// <summary> Time of flight, the time a body takes to move between two points of its orbit. </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Mean_anomaly">wikipedia</a></remarks>
public static class TimeOfFlight
{
    /// <summary> From the mean anomalies at both points, <c>(M2 - M1) / n</c>. </summary>
    /// <remarks> Add whole turns to the final mean anomaly to pass the pericenter, see <see cref="MeanAnomaly.FromEccentricAnomaly{N}"/>. </remarks>
    /// <param name="initialMeanAnomaly"> Mean anomaly at the start in radians. </param>
    /// <param name="finalMeanAnomaly"> Mean anomaly at the end in radians. </param>
    /// <param name="meanMotion"> Mean motion, see <see cref="MeanMotion"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMeanAnomaly<N>(N initialMeanAnomaly, N finalMeanAnomaly, N meanMotion)
        where N : INumberBase<N>
        =>
        (finalMeanAnomaly - initialMeanAnomaly) / meanMotion;

    /// <summary> Time since the pericenter on a parabolic orbit, Barker's equation <c>t = sqrt(p^3 / (G * M)) / 2 * (D + D^3 / 3)</c>. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Parabolic_trajectory#Barker's_equation">wikipedia</a>.
    /// The inverse of <see cref="ParabolicAnomaly.FromTime{N}"/>.
    /// </remarks>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="semiLatusRectum"> Semi-latus rectum of the orbit, twice the distance of the pericenter. </param>
    /// <param name="parabolicAnomaly"> Parabolic anomaly, see <see cref="ParabolicAnomaly"/>. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static N FromParabolicAnomaly<N>(N mass, N semiLatusRectum, N parabolicAnomaly, N gravitationalConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(semiLatusRectum * semiLatusRectum * semiLatusRectum / (gravitationalConstant * mass)) / N.CreateTruncating(2)
        * (parabolicAnomaly + parabolicAnomaly * parabolicAnomaly * parabolicAnomaly / N.CreateTruncating(3));

    /// <summary> Time of the Hohmann transfer between two circular orbits, half the period of the ellipse that touches both. </summary>
    /// <remarks> See <see cref="DeltaV.Hohmann{N}"/>. </remarks>
    /// <param name="mass"> Mass of the central body. </param>
    /// <param name="initialRadius"> Radius of the initial circular orbit. </param>
    /// <param name="finalRadius"> Radius of the final circular orbit. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static N Hohmann<N>(N mass, N initialRadius, N finalRadius, N gravitationalConstant)
        where N : ITrigonometricFunctions<N>, IRootFunctions<N>
        => HalfPeriod(mass, initialRadius, finalRadius, gravitationalConstant);

    /// <summary> Time of the bi-elliptic transfer, half the periods of both of its ellipses. </summary>
    /// <remarks> See <see cref="DeltaV.BiElliptic{N}"/>. </remarks>
    /// <param name="mass"> Mass of the central body. </param>
    /// <param name="initialRadius"> Radius of the initial circular orbit. </param>
    /// <param name="finalRadius"> Radius of the final circular orbit. </param>
    /// <param name="intermediateRadius"> Radius of the far apocenter of both ellipses. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static N BiElliptic<N>(N mass, N initialRadius, N finalRadius, N intermediateRadius, N gravitationalConstant)
        where N : ITrigonometricFunctions<N>, IRootFunctions<N>
        => HalfPeriod(mass, initialRadius, intermediateRadius, gravitationalConstant) + HalfPeriod(mass, finalRadius, intermediateRadius, gravitationalConstant);

    // half the period of the ellipse between the apses
    private static N HalfPeriod<N>(N mass, N pericenter, N apocenter, N gravitationalConstant)
        where N : ITrigonometricFunctions<N>, IRootFunctions<N>
        => OrbitalPeriod.FromSemiMajorAxis(mass, SemiMajorAxis.FromApses(pericenter, apocenter), gravitationalConstant) / N.CreateTruncating(2);
}
