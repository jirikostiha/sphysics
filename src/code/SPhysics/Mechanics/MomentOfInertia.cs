using System.Numerics;
using System.Runtime.CompilerServices;

using SMath.Geometry2D;
using SMath.Geometry3D;

namespace SPhysics.Mechanics;

/// <summary>Moment of inertia quantity.</summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Moment_of_inertia">wikipedia</a>
/// <a href="https://mathworld.wolfram.com/MomentofInertia.html">wolfram</a>
/// <a href="https://en.wikipedia.org/wiki/Moment_of_inertia">wikipedia</a>
/// <a href="https://en.wikipedia.org/wiki/List_of_moments_of_inertia">wikipedia</a>
/// </remarks>
public static class MomentOfInertia
{
    public const string Name = "moment of inertia";
    public const string DefaultSymbol = "I";
    public const string Dimension = Mass.Dimension + " " + Length.Dimension + "+2";

    /// <summary> Moment of inertia of a body spinning at the angular velocity with the angular momentum, <c>L / omega</c>. </summary>
    public static N FromAngularMomentum<N>(N angularMomentum, N angularVelocity)
        where N : IDivisionOperators<N, N, N>
        =>
        angularMomentum / angularVelocity;

    /// <summary>
    /// Moment of inertia about an axis parallel to one through the centre of mass, the parallel axis (Steiner) theorem,
    /// <c>I = I_cm + m * d^2</c>.
    /// </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Parallel_axis_theorem">wikipedia</a></remarks>
    /// <param name="centerOfMassMoment"> Moment of inertia about the axis through the centre of mass. </param>
    /// <param name="mass"> Mass of the body. </param>
    /// <param name="distance"> Distance between the two parallel axes. </param>
    public static N ParallelAxis<N>(N centerOfMassMoment, N mass, N distance)
        where N : IMultiplyOperators<N, N, N>, IAdditionOperators<N, N, N>
        =>
        centerOfMassMoment + mass * (distance * distance);

    /// <summary> Moment of inertia about an axis through the point an inertia tensor is taken about, <c>n^T * I * n</c>. </summary>
    /// <param name="inertiaTensor"> Inertia tensor of the body. </param>
    /// <param name="axis"> Unit vector along the axis. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromInertiaTensor<N>((N XX, N YY, N ZZ, N XY, N XZ, N YZ) inertiaTensor, (N X, N Y, N Z) axis)
        where N : INumberBase<N>
        =>
        GeometricVector3.DotProduct.FromCartesian(axis, InertiaTensor.Apply(inertiaTensor, axis));

    #region objects

    /// <summary> Point mass at a distance from the axis of rotation.. </summary>
    public static N Point<N>(N mass, N distanceRadius)
        where N : IMultiplyOperators<N, N, N>
        =>
        mass * (distanceRadius * distanceRadius);

    /// <summary>
    /// Two point masses a distance apart, about the axis through their center of mass perpendicular to the line
    /// between them, <c>mu * d^2</c>.
    /// </summary>
    public static N TwoPoints<N>(N mass1, N mass2, N distance)
        where N : INumberBase<N>
        =>
        ReducedMass.FromMasses(mass1, mass2) * (distance * distance);

    /// <summary>
    /// Point masses in a plane about the axis through <paramref name="origin"/> perpendicular to the plane,
    /// <c>sum(m * |r - o|^2)</c>.
    /// </summary>
    /// <param name="positions"> Positions of the points. </param>
    /// <param name="masses"> Masses of the points, as many as there are positions. </param>
    /// <param name="origin"> Point the axis passes through. </param>
    public static N Total<N>(ReadOnlySpan<(N X, N Y)> positions, ReadOnlySpan<N> masses, (N X, N Y) origin)
        where N : INumberBase<N>
    {
        SystemSpans.RequireLengths(positions.Length, masses.Length);

        N total = N.Zero;
        for (int i = 0; i < positions.Length; i++)
        {
            var arm = GeometricVector2.Direction.FromCartesian(origin, positions[i]);
            total += masses[i] * GeometricVector2.DotProduct.FromCartesian(arm, arm);
        }

        return total;
    }

    /// <summary>
    /// Polar moment of point masses in space about the point <paramref name="origin"/>, <c>sum(m * |r - o|^2)</c>; it is
    /// half the sum of the moments about three perpendicular axes through the point, not a moment about an axis.
    /// </summary>
    /// <param name="positions"> Positions of the points. </param>
    /// <param name="masses"> Masses of the points, as many as there are positions. </param>
    /// <param name="origin"> Point the moment is taken about. </param>
    public static N Polar<N>(ReadOnlySpan<(N X, N Y, N Z)> positions, ReadOnlySpan<N> masses, (N X, N Y, N Z) origin)
        where N : INumberBase<N>
    {
        SystemSpans.RequireLengths(positions.Length, masses.Length);

        N total = N.Zero;
        for (int i = 0; i < positions.Length; i++)
        {
            var arm = GeometricVector3.Direction.FromCartesian(origin, positions[i]);
            total += masses[i] * GeometricVector3.DotProduct.FromCartesian(arm, arm);
        }

        return total;
    }

    #endregion
}
