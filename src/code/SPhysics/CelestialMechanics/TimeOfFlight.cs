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
}
