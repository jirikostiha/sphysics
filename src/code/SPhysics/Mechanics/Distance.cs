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

    /// <summary> Distance of two bodies that attract each other by the given gravitational force, <c>sqrt(G * m1 * m2 / |F|)</c>. </summary>
    /// <param name="mass1"> Mass of body 1. </param>
    /// <param name="mass2"> Mass of body 2. </param>
    /// <param name="force"> Force between the bodies, of either sign; <see cref="Gravitation.GravitationalForce"/> gives a negative one. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromGravitation<N>(N mass1, N mass2, N force, N gravitationalConstant)
        where N : IRootFunctions<N>
        =>
        // divided before the second mass, the product of the masses alone would leave float
        N.Sqrt(gravitationalConstant * mass1 / N.Abs(force) * mass2);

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
