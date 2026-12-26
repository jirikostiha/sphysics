using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry2D;

namespace SPhysics.CelestialMechanics;

/// <summary> Turn angle of a flyby, the angle between the incoming and the outgoing asymptote of a hyperbolic orbit. </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Hyperbolic_trajectory#Eccentricity_and_angle_between_approach_and_departure">wikipedia</a></remarks>
public static class TurnAngle
{
    /// <summary> From the eccentricity, <c>2 * asin(1 / e)</c>. </summary>
    /// <remarks> Twice the true anomaly of the asymptote less pi, see <see cref="Hyperbola.Asymptote.PolarAngle"/>. </remarks>
    /// <param name="eccentricity"> Orbital eccentricity, e &gt; 1. </param>
    /// <returns> Angle in radians, from pi for a parabola to zero for a straight line. </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromEccentricity<N>(N eccentricity)
        where N : ITrigonometricFunctions<N>
        =>
        N.CreateTruncating(2) * N.Asin(N.One / eccentricity);
}
