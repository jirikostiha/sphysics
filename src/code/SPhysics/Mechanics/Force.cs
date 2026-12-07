using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Force quantity.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Force">wikipedia</a></remarks>
public static class Force
{
    public const string Name = "force";
    public const string DefaultSymbol = "F";
    public const string Dimension = Length.Dimension + " " + Mass.Dimension + " " + Time.Dimension + "-2";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromAcceleration<N>(N mass, N acceleration)
        where N : IMultiplyOperators<N, N, N>
        =>
        mass * acceleration;

    /// <summary> Force as a change of momentum over a time span. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMomentum<N>(N momentumChange, N time)
        where N : IDivisionOperators<N, N, N>
        =>
        momentumChange / time;

    /// <summary> Centripetal force holding a body of the mass moving at the speed on a circle of the radius, <c>m * v^2 / r</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Centripetal_force">wikipedia</a></remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Centripetal<N>(N mass, N velocity, N radius)
        where N : IMultiplyOperators<N, N, N>, IDivisionOperators<N, N, N>
        =>
        mass * Acceleration.Centripetal(velocity, radius);

    /// <summary>
    /// Restoring force of a linear spring stretched or compressed by the displacement, <c>-k * x</c>, Hooke's law;
    /// the force of <see cref="PotentialEnergy.Elastic{N}"/>.
    /// </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Hooke%27s_law">wikipedia</a></remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Elastic<N>(N springConstant, N displacement)
        where N : INumberBase<N>
        =>
        -(springConstant * displacement);
}
