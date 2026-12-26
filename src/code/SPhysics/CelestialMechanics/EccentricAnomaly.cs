using System.Numerics;
using SMath.Geometry2D;

namespace SPhysics.CelestialMechanics;

/// <summary>Eccentric anomaly, the angle that places a body on its elliptic orbit seen from the center of the ellipse.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Eccentric_anomaly">wikipedia</a></remarks>
public static class EccentricAnomaly
{
    private const int MaxIterations = 128;

    /// <summary>Eccentric anomaly from the mean anomaly, the solution of Kepler's equation M = E - e * sin(E).</summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Kepler%27s_equation">wikipedia</a>
    /// The inverse of <see cref="MeanAnomaly.FromEccentricAnomaly{N}"/>, solved by Newton's method to the full precision of <typeparamref name="N"/>.
    /// </remarks>
    /// <param name="meanAnomaly"> Mean anomaly in radians. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <returns> Eccentric anomaly in radians, in the same turn as the mean anomaly. </returns>
    public static N FromMeanAnomaly<N>(N meanAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
    {
        // solve on [-pi, pi], where the starting guess is reliable, then add the whole turns back
        N reduced = N.Ieee754Remainder(meanAnomaly, N.Tau);
        N turns = meanAnomaly - reduced;

        // Danby's starting guess keeps Newton's method convergent for every 0 <= e < 1,
        // the sign of sin(M) is the sign of M on [-pi, pi]
        N anomaly = reduced + N.CreateTruncating(0.85) * eccentricity * N.CopySign(N.One, reduced);
        N previous = N.NaN;
        for (int i = 0; i < MaxIterations; i++)
        {
            N next = anomaly - (MeanAnomaly.FromEccentricAnomaly(anomaly, eccentricity) - reduced) / MeanAnomaly.RateByEccentricAnomaly(anomaly, eccentricity);
            if (next == anomaly)
            {
                break;
            }

            // rounding can leave two numbers alternating for good; take the one the last iteration would end on
            if (next == previous)
            {
                anomaly = (MaxIterations - i) % 2 == 0 ? anomaly : next;
                break;
            }

            (previous, anomaly) = (anomaly, next);
        }

        return anomaly + turns;
    }

    /// <summary> Eccentric anomaly from the true anomaly, <c>tan(E/2) = sqrt((1 - e) / (1 + e)) * tan(v/2)</c>. </summary>
    /// <remarks>
    /// The inverse of <see cref="TrueAnomaly.FromEccentricAnomaly{N}"/>, the parametric angle of the point of the ellipse,
    /// see <see cref="Ellipse.ParametricAngle"/>. The result follows the true anomaly continuously and keeps its whole turns.
    /// </remarks>
    /// <param name="trueAnomaly"> True anomaly in radians. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <returns> Eccentric anomaly in radians, in the same turn as the true anomaly. </returns>
    public static N FromTrueAnomaly<N>(N trueAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
        =>
        Ellipse.ParametricAngle.FromPolarAngle(eccentricity, trueAnomaly);
}
