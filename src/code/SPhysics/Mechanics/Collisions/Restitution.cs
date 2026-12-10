using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics.Collisions;

/// <summary>
/// Coefficient of restitution <c>e</c>: the ratio of the normal speed of separation after an impact to the normal speed
/// of approach before it, 1 for an elastic impact and 0 for one that leaves the bodies together.
/// </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Coefficient_of_restitution">wikipedia</a></remarks>
public static class Restitution
{
    /// <summary> Share of the kinetic energy of the normal approach that the bodies keep after the impact, <c>e^2</c>. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N RetainedEnergyShare<N>(N restitution)
        where N : INumberBase<N>
        =>
        restitution * restitution;

    /// <summary> Share of the kinetic energy of the normal approach that the impact absorbs, <c>1 - e^2</c>. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N AbsorbedEnergyShare<N>(N restitution)
        where N : INumberBase<N>
        =>
        N.One - RetainedEnergyShare(restitution);
}
