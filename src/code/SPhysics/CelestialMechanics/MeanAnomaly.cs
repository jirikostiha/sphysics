namespace SPhysics.CelestialMechanics;

using System;
using System.Numerics;

/// <summary>Mean anomaly</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Mean_anomaly">wikipedia</a></remarks>
public static class MeanAnomaly
{
    /// <summary> Mean anomaly from the eccentric anomaly, Kepler's equation <c>M = E - e * sin(E)</c>. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Kepler%27s_equation">wikipedia</a>.
    /// The inverse of <see cref="EccentricAnomaly.FromMeanAnomaly{N}"/>.
    /// </remarks>
    /// <param name="eccentricAnomaly"> Eccentric anomaly in radians. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <returns> Mean anomaly in radians, in the same turn as the eccentric anomaly. </returns>
    public static N FromEccentricAnomaly<N>(N eccentricAnomaly, N eccentricity)
        where N : ITrigonometricFunctions<N>
        =>
        eccentricAnomaly - eccentricity * N.Sin(eccentricAnomaly);

    /// <summary> Hyperbolic mean anomaly from the hyperbolic anomaly, Kepler's equation of a hyperbolic orbit <c>M = e * sinh(H) - H</c>. </summary>
    /// <remarks> The inverse of <see cref="HyperbolicAnomaly.FromMeanAnomaly{N}"/>. </remarks>
    /// <param name="hyperbolicAnomaly"> Hyperbolic anomaly, see <see cref="HyperbolicAnomaly"/>. </param>
    /// <param name="eccentricity"> Orbital eccentricity, e &gt; 1. </param>
    public static N FromHyperbolicAnomaly<N>(N hyperbolicAnomaly, N eccentricity)
        where N : IHyperbolicFunctions<N>
        =>
        eccentricity * N.Sinh(hyperbolicAnomaly) - hyperbolicAnomaly;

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
