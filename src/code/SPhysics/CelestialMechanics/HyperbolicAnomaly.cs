using System.Numerics;
using SMath.Geometry2D;

namespace SPhysics.CelestialMechanics;

/// <summary> Hyperbolic anomaly, the hyperbolic parametric angle that places a body on its hyperbolic orbit. </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Hyperbolic_trajectory">wikipedia</a>
/// The counterpart of <see cref="EccentricAnomaly"/> for an eccentricity above 1, see <see cref="Hyperbola.ParametricAngle"/>.
/// </remarks>
public static class HyperbolicAnomaly
{
    private const int MaxIterations = 128;

    /// <summary> From the mean anomaly, the solution of the hyperbolic Kepler's equation <c>M = e * sinh(H) - H</c>. </summary>
    /// <remarks>
    /// The inverse of <see cref="MeanAnomaly.FromHyperbolicAnomaly{N}"/>, solved by Newton's method to the full precision of
    /// <typeparamref name="N"/>. The iteration starts above the root, where the equation is convex, so it descends monotonically.
    /// </remarks>
    /// <param name="meanAnomaly"> Hyperbolic mean anomaly, see <see cref="MeanAnomaly.FromTime{N}"/> with <see cref="MeanMotion.FromSemiMajorAxis{N}"/>. </param>
    /// <param name="eccentricity"> Orbital eccentricity, e &gt; 1. </param>
    public static N FromMeanAnomaly<N>(N meanAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
    {
        // the equation is odd, solve it for |M| and give the sign back
        N mean = N.Abs(meanAnomaly);

        // upper bounds of the root from e * sinh(H) - H >= (e - 1) * sinh(H), >= e * H^3 / 6 and, for H >= 2.5, >= sinh(H) / 2
        N anomaly = N.Min(
            N.Asinh(mean / (eccentricity - N.One)),
            N.Min(N.Cbrt(N.CreateTruncating(6) * mean / eccentricity), N.Max(N.CreateTruncating(2.5), N.Asinh(N.CreateTruncating(2) * mean))));

        for (int i = 0; i < MaxIterations; i++)
        {
            N next = anomaly - (MeanAnomaly.FromHyperbolicAnomaly(anomaly, eccentricity) - mean) / MeanAnomaly.RateByHyperbolicAnomaly(anomaly, eccentricity);
            if (!(next < anomaly))
            {
                break;
            }

            anomaly = next;
        }

        return N.CopySign(anomaly, meanAnomaly);
    }

    /// <summary> From the true anomaly, <c>tanh(H/2) = sqrt((e - 1) / (e + 1)) * tan(v/2)</c>. </summary>
    /// <remarks>
    /// The inverse of <see cref="TrueAnomaly.FromHyperbolicAnomaly{N}"/>, see <see cref="Hyperbola.ParametricAngle"/>.
    /// NaN beyond the asymptotes, see <see cref="TrueAnomaly.Asymptote{N}"/>.
    /// </remarks>
    /// <param name="trueAnomaly"> True anomaly in radians. </param>
    /// <param name="eccentricity"> Orbital eccentricity, e &gt; 1. </param>
    public static N FromTrueAnomaly<N>(N trueAnomaly, N eccentricity)
        where N : IFloatingPointIeee754<N>
        =>
        Hyperbola.ParametricAngle.FromPolarAngle(eccentricity, trueAnomaly);
}
