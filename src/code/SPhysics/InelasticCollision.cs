using System.Numerics;
using System.Runtime.CompilerServices;

using SMath.Geometry2D;
using SMath.Geometry3D;

namespace SPhysics;

/// <summary>
/// Inelastic collision: two bodies that lose a part of their kinetic energy, in the perfectly inelastic case all of the
/// energy of their relative motion as they stick together and move on as one.
/// </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Inelastic_collision">wikipedia</a></remarks>
public static class InelasticCollision
{
    /// <summary> Velocity of the merged body in a plane, the velocity of the center of mass of the two. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N X, N Y) MergedVelocity<N>((N X, N Y) velocity1, N mass1, (N X, N Y) velocity2, N mass2)
        where N : INumberBase<N>
        =>
        CenterOfMass.Eval(velocity1, mass1, velocity2, mass2);

    /// <summary> Velocity of the merged body in space, the velocity of the center of mass of the two. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N X, N Y, N Z) MergedVelocity<N>((N X, N Y, N Z) velocity1, N mass1, (N X, N Y, N Z) velocity2, N mass2)
        where N : INumberBase<N>
        =>
        CenterOfMass.Eval(velocity1, mass1, velocity2, mass2);

    /// <summary>
    /// Kinetic energy the merging turns into heat in a plane, <c>mu * |v1 - v2|^2 / 2</c>: all of the energy of the
    /// motion of the two relative to their center of mass.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N EnergyLoss<N>((N X, N Y) velocity1, N mass1, (N X, N Y) velocity2, N mass2)
        where N : INumberBase<N>
        =>
        KineticEnergy.Linear(ReducedMass.Eval(mass1, mass2), GeometricVector2.Direction.FromCartesian(velocity2, velocity1));

    /// <summary>
    /// Kinetic energy the merging turns into heat in space, <c>mu * |v1 - v2|^2 / 2</c>: all of the energy of the
    /// motion of the two relative to their center of mass.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N EnergyLoss<N>((N X, N Y, N Z) velocity1, N mass1, (N X, N Y, N Z) velocity2, N mass2)
        where N : INumberBase<N>
        =>
        KineticEnergy.Linear(ReducedMass.Eval(mass1, mass2), GeometricVector3.Direction.FromCartesian(velocity2, velocity1));

    /// <summary>
    /// Velocities after a head-on collision on a line in which the bodies separate at a share of their approach speed,
    /// <c>v1' = v1 - (1 + e) * mu * (v1 - v2) / m1</c>, <c>v2' = v2 + (1 + e) * mu * (v1 - v2) / m2</c>.
    /// </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Coefficient_of_restitution">wikipedia</a>.
    /// A restitution of 1 gives <see cref="ElasticCollision.HeadOn1D{N}"/>, 0 the merged velocity
    /// of both, as <c>MergedVelocity</c>. A body with zero mass is treated as infinite mass and its velocity is unchanged, as in
    /// <see cref="ElasticCollision.HeadOn1D{N}"/>. The impulse acts whichever way the bodies move, so pass bodies that
    /// approach each other.
    /// </remarks>
    /// <param name="m1"> Mass of the first body. </param>
    /// <param name="v1"> Velocity of the first body before the collision. </param>
    /// <param name="m2"> Mass of the second body. </param>
    /// <param name="v2"> Velocity of the second body before the collision. </param>
    /// <param name="restitution"> Coefficient of restitution, see <see cref="Restitution"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N V1, N V2) HeadOn1D<N>(N m1, N v1, N m2, N v2, N restitution)
        where N : INumberBase<N>, IComparisonOperators<N, N, bool>
    {
        N invMass1 = m1 > N.Zero ? N.One / m1 : N.Zero;
        N invMass2 = m2 > N.Zero ? N.One / m2 : N.Zero;
        N totalInverseMass = invMass1 + invMass2;
        if (totalInverseMass <= N.Zero)
            return (v1, v2);

        // the reduced mass is the inverse of the total inverse mass
        N impulse = Restitution.NormalVelocityChange(restitution, v1 - v2) / totalInverseMass;

        return (v1 - impulse * invMass1, v2 + impulse * invMass2);
    }
}
