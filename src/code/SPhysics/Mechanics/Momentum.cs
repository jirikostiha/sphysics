using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Momentum quantity.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Momentum">wikipedia</a></remarks>
public static class Momentum
{
    public const string Name = "momentum";
    public const string DefaultSymbol = "p";
    public const string Dimension = Mass.Dimension + " " + Length.Dimension + " " + Time.Dimension + "-1";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromVelocity<N>(N mass, N velocity)
        where N : IMultiplyOperators<N, N, N>
        =>
        mass * velocity;

    /// <summary> Momentum of a photon, or of any particle by its de Broglie wavelength, <c>h / lambda</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Matter_wave">wikipedia</a></remarks>
    /// <param name="wavelength"> Wavelength of the photon or the particle. </param>
    /// <param name="planckConstant"> Planck constant, <see cref="PlanckConstant.Value"/> in real world. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromWavelength<N>(N wavelength, N planckConstant)
        where N : IDivisionOperators<N, N, N>
        =>
        planckConstant / wavelength;

    /// <summary> Total momentum of bodies in a plane, <c>sum(m * v)</c>. </summary>
    /// <param name="velocities"> Velocities of the bodies. </param>
    /// <param name="masses"> Masses of the bodies, as many as there are velocities. </param>
    public static (N X, N Y) Total<N>(ReadOnlySpan<(N X, N Y)> velocities, ReadOnlySpan<N> masses)
        where N : INumberBase<N>
        =>
        SystemSpans.MassWeighted<N, N>(velocities, masses).Sum;

    /// <summary> Total momentum of bodies in space, <c>sum(m * v)</c>. </summary>
    /// <param name="velocities"> Velocities of the bodies. </param>
    /// <param name="masses"> Masses of the bodies, as many as there are velocities. </param>
    public static (N X, N Y, N Z) Total<N>(ReadOnlySpan<(N X, N Y, N Z)> velocities, ReadOnlySpan<N> masses)
        where N : INumberBase<N>
        =>
        SystemSpans.MassWeighted<N, N>(velocities, masses).Sum;
}
