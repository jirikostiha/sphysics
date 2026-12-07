using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Distance quantity, a length travelled or between two points.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Distance">wikipedia</a></remarks>
public static class Distance
{
    public const string Name = "distance";
    public const string DefaultSymbol = "d";
    public const string Dimension = Length.Dimension;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromGravitation<N>(N mass1, N mass2, N force, N gravitationalConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(gravitationalConstant * mass1 * mass2 / force);

    /// <summary> Distance travelled at a constant velocity over a time span. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromVelocity<N>(N velocity, N time)
        where N : IMultiplyOperators<N, N, N>
        =>
        velocity * time;

    /// <summary> Distance travelled at a constant acceleration over a time span, <c>v0 * t + a * t^2 / 2</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Equations_of_motion">wikipedia</a></remarks>
    /// <param name="initialVelocity"> Velocity at the start of the time span. </param>
    /// <param name="acceleration"> Constant acceleration. </param>
    /// <param name="time"> Time span. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromAcceleration<N>(N initialVelocity, N acceleration, N time)
        where N : INumberBase<N>
        =>
        (initialVelocity * time) + (acceleration * time * time / N.CreateChecked(2));
}
