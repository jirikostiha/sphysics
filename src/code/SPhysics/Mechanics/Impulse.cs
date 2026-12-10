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

    /// <summary> Impulse two bodies exchange along the normal of their impact, <c>(1 + e) * mu * v_n</c>. </summary>
    /// <param name="restitution"> Coefficient of restitution. </param>
    /// <param name="reducedMass"> Reduced mass of the two bodies, <see cref="ReducedMass.FromMasses{N}"/>. </param>
    /// <param name="normalVelocity"> Normal velocity of the bodies relative to each other before the impact. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromRestitution<N>(N restitution, N reducedMass, N normalVelocity)
        where N : INumberBase<N>
        =>
        reducedMass * Velocity.FromRestitution(restitution, normalVelocity);
}
