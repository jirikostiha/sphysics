using System.Numerics;
using System.Runtime.CompilerServices;

using SMath.Geometry2D;
using SMath.Geometry3D;

namespace SPhysics.Mechanics.Collisions;

/// <summary>
/// Inelastic collision: two bodies that lose a part of their kinetic energy, in the perfectly inelastic case all of the
/// energy of their relative motion as they stick together and move on as one.
/// </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Inelastic_collision">wikipedia</a></remarks>
public static class InelasticCollision
{
    /// <summary> Velocity of the merged body in a plane, the velocity of the center of mass of the two. </summary>
    /// <remarks>
    /// A body of infinite mass is immovable and the merged body keeps its velocity. Both massless or both infinite
    /// leave the result undefined, NaN for a floating point type.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N X, N Y) MergedVelocity<N>((N X, N Y) velocity1, N mass1, (N X, N Y) velocity2, N mass2)
        where N : INumberBase<N>
    {
        // the share of the other body is the weight of each velocity, m1 / (m1 + m2) for the first
        var (share1, share2) = ReducedMass.Shares(mass1, mass2);
        return ((velocity1.X * share2) + (velocity2.X * share1), (velocity1.Y * share2) + (velocity2.Y * share1));
    }

    /// <summary> Velocity of the merged body in space, the velocity of the center of mass of the two. </summary>
    /// <remarks>
    /// A body of infinite mass is immovable and the merged body keeps its velocity. Both massless or both infinite
    /// leave the result undefined, NaN for a floating point type.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N X, N Y, N Z) MergedVelocity<N>((N X, N Y, N Z) velocity1, N mass1, (N X, N Y, N Z) velocity2, N mass2)
        where N : INumberBase<N>
    {
        var (share1, share2) = ReducedMass.Shares(mass1, mass2);
        return (
            (velocity1.X * share2) + (velocity2.X * share1),
            (velocity1.Y * share2) + (velocity2.Y * share1),
            (velocity1.Z * share2) + (velocity2.Z * share1));
    }

    /// <summary>
    /// Kinetic energy the merging turns into heat in a plane, <c>mu * |v1 - v2|^2 / 2</c>: all of the energy of the
    /// motion of the two relative to their center of mass.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N EnergyLoss<N>((N X, N Y) velocity1, N mass1, (N X, N Y) velocity2, N mass2)
        where N : INumberBase<N>
        =>
        KineticEnergy.Linear(ReducedMass.FromMasses(mass1, mass2), GeometricVector2.Direction.FromCartesian(velocity2, velocity1));

    /// <summary>
    /// Kinetic energy the merging turns into heat in space, <c>mu * |v1 - v2|^2 / 2</c>: all of the energy of the
    /// motion of the two relative to their center of mass.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N EnergyLoss<N>((N X, N Y, N Z) velocity1, N mass1, (N X, N Y, N Z) velocity2, N mass2)
        where N : INumberBase<N>
        =>
        KineticEnergy.Linear(ReducedMass.FromMasses(mass1, mass2), GeometricVector3.Direction.FromCartesian(velocity2, velocity1));

    /// <summary>
    /// Velocities after a head-on collision on a line in which the bodies separate at a share of their approach speed,
    /// <c>v1' = v1 - (1 + e) * m2 / (m1 + m2) * (v1 - v2)</c>, <c>v2' = v2 + (1 + e) * m1 / (m1 + m2) * (v1 - v2)</c>.
    /// </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Coefficient_of_restitution">wikipedia</a>.
    /// A restitution of 1 gives <see cref="ElasticCollision.HeadOn1D{N}"/>, 0 the merged velocity of both.
    /// A body of infinite mass is immovable and keeps its velocity; a massless one leaves the other undisturbed and
    /// separates from it at <c>e</c> times their approach speed. Both massless or both infinite leave the result
    /// undefined, NaN for a floating point type. The impulse acts whichever way the bodies move, so pass bodies that
    /// approach each other.
    /// </remarks>
    /// <param name="m1"> Mass of the first body, <see cref="double.PositiveInfinity"/> for an immovable one. </param>
    /// <param name="v1"> Velocity of the first body before the collision. </param>
    /// <param name="m2"> Mass of the second body, <see cref="double.PositiveInfinity"/> for an immovable one. </param>
    /// <param name="v2"> Velocity of the second body before the collision. </param>
    /// <param name="restitution"> Coefficient of restitution, see <see cref="Restitution"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N V1, N V2) HeadOn1D<N>(N m1, N v1, N m2, N v2, N restitution)
        where N : INumberBase<N>
    {
        var (share1, share2) = ReducedMass.Shares(m1, m2);
        N change = Restitution.NormalVelocityChange(restitution, v1 - v2);

        return (v1 - (change * share1), v2 + (change * share2));
    }
}