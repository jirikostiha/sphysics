namespace SPhysics.CelestialMechanics;

using System.Numerics;
using SMath.Functions1;

/// <summary>Mean anomaly</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Mean_anomaly">wikipedia</a></remarks>
public static class MeanAnomaly
{
    // anomaly up to which E - sin(E) is taken from the series, the whole range Stumpff3 has one for
    private const double SeriesLimit = 2;

    /// <summary> Mean anomaly from the eccentric anomaly, Kepler's equation <c>M = E - e * sin(E)</c>. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Kepler%27s_equation">wikipedia</a>.
    /// The inverse of <see cref="EccentricAnomaly.FromMeanAnomaly{N}"/>.
    /// </remarks>
    /// <param name="eccentricAnomaly"> Eccentric anomaly in radians. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <returns> Mean anomaly in radians, in the same turn as the eccentric anomaly. </returns>
    public static N FromEccentricAnomaly<N>(N eccentricAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
        =>
        N.Abs(eccentricAnomaly) < N.CreateTruncating(SeriesLimit)
            ? NearPericenter(N.One - eccentricity, eccentricity, eccentricAnomaly, eccentricAnomaly * eccentricAnomaly)
            : eccentricAnomaly - eccentricity * N.Sin(eccentricAnomaly);

    /// <summary> Hyperbolic mean anomaly from the hyperbolic anomaly, Kepler's equation of a hyperbolic orbit <c>M = e * sinh(H) - H</c>. </summary>
    /// <remarks> The inverse of <see cref="HyperbolicAnomaly.FromMeanAnomaly{N}"/>. </remarks>
    /// <param name="hyperbolicAnomaly"> Hyperbolic anomaly, see <see cref="HyperbolicAnomaly"/>. </param>
    /// <param name="eccentricity"> Orbital eccentricity, e &gt; 1. </param>
    public static N FromHyperbolicAnomaly<N>(N hyperbolicAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
        =>
        N.Abs(hyperbolicAnomaly) < N.CreateTruncating(SeriesLimit)
            ? NearPericenter(eccentricity - N.One, eccentricity, hyperbolicAnomaly, -hyperbolicAnomaly * hyperbolicAnomaly)
            : eccentricity * N.Sinh(hyperbolicAnomaly) - hyperbolicAnomaly;

    /// <summary> Rate of the mean anomaly by the eccentric one, <c>1 - e * cos(E)</c>, which is <c>r / a</c>. </summary>
    internal static N RateByEccentricAnomaly<N>(N eccentricAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
        => N.One - eccentricity + eccentricity * eccentricAnomaly * eccentricAnomaly * Stumpff2.Eval(eccentricAnomaly * eccentricAnomaly);

    /// <summary> Rate of the hyperbolic mean anomaly by the hyperbolic one, <c>e * cosh(H) - 1</c>. </summary>
    internal static N RateByHyperbolicAnomaly<N>(N hyperbolicAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
        => eccentricity - N.One + eccentricity * hyperbolicAnomaly * hyperbolicAnomaly * Stumpff2.Eval(-hyperbolicAnomaly * hyperbolicAnomaly);

    // Kepler's equation as |1 - e| * E + e * (E - sin(E)), the difference by its series: near the pericenter of an almost
    // parabolic orbit E and e * sin(E) cancel each other almost whole
    private static N NearPericenter<N>(N deficit, N eccentricity, N anomaly, N square)
        where N : IFloatingPointIeee754<N>
        => anomaly * (deficit + eccentricity * N.Abs(square) * Stumpff3.Eval(square));

    /// <summary> From the mean longitude, <c>M = L - longitude of the pericenter</c>. </summary>
    /// <remarks> The inverse of <see cref="MeanLongitude.FromMeanAnomaly{N}"/>. </remarks>
    public static N FromMeanLongitude<N>(N longitudeOfThePericenter, N meanLongitude)
        where N : ISubtractionOperators<N, N, N>
        =>
        meanLongitude - longitudeOfThePericenter;

    /// <summary> Mean anomaly after a time since the epoch, <c>M = M0 + n * t</c>. </summary>
    /// <remarks> Not reduced to one turn; <see cref="EccentricAnomaly.FromMeanAnomaly{N}"/> accepts any number of turns. </remarks>
    /// <param name="epochMeanAnomaly"> Mean anomaly at the epoch in radians. </param>
    /// <param name="meanMotion"> Mean motion, see <see cref="MeanMotion"/>. </param>
    /// <param name="time"> Time elapsed since the epoch. </param>
    public static N FromTime<N>(N epochMeanAnomaly, N meanMotion, N time)
        where N : INumberBase<N>
        =>
        epochMeanAnomaly + meanMotion * time;
}
