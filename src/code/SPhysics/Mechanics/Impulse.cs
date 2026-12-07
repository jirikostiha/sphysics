using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Impulse quantity.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Impulse_(physics)">wikipedia</a></remarks>
public static class Impulse
{
    public const string Name = "impulse";
    public const string DefaultSymbol = "J";
    public const string Dimension = Length.Dimension + " " + Mass.Dimension + " " + Time.Dimension + "-1";

    /// <summary> Impulse of a constant force acting over a time span. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromForce<N>(N force, N time)
        where N : IMultiplyOperators<N, N, N>
        =>
        force * time;

    /// <summary> Impulse that changes the momentum of a body from the initial to the final one, <c>p2 - p1</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Impulse_(physics)#Impulse%E2%80%93momentum_theorem">wikipedia</a></remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMomentum<N>(N initialMomentum, N finalMomentum)
        where N : ISubtractionOperators<N, N, N>
        =>
        finalMomentum - initialMomentum;
}
