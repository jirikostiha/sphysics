using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Friction force.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Friction">wikipedia</a></remarks>
public static class FrictionForce
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Static<N>(N normalForce, N staticFrictionCoefficient)
        where N : IMultiplyOperators<N, N, N>
        =>
        normalForce * staticFrictionCoefficient;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Kinetic<N>(N normalForce, N kineticFrictionCoefficient)
        where N : IMultiplyOperators<N, N, N>
        =>
        normalForce * kineticFrictionCoefficient;

    /// <summary> Rolling resistance of a wheel or a ball rolling on a surface, <c>Crr * N</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Rolling_resistance">wikipedia</a></remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Rolling<N>(N normalForce, N rollingFrictionCoefficient)
        where N : IMultiplyOperators<N, N, N>
        =>
        normalForce * rollingFrictionCoefficient;
}
