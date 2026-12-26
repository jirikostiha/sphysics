using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Center of mass or balance point.</summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Center_of_mass">wikipedia</a>
/// <para> Without mass the center is not defined: a floating point type then gives NaN. </para>
/// </remarks>
public static class CenterOfMass
{
    /// <summary> Center of mass of points in a plane, <c>sum(m * r) / sum(m)</c>. </summary>
    /// <param name="positions"> Positions of the points. </param>
    /// <param name="masses"> Masses of the points, as many as there are positions. </param>
    public static (N X, N Y) FromPositions<N>(ReadOnlySpan<(N X, N Y)> positions, ReadOnlySpan<N> masses)
        where N : INumberBase<N>
    {
        // m * r of the Sun at the distance of a planet leaves float
        return NarrowFloat.Is<N>() ? Center<double>(positions, masses) : Center<N>(positions, masses);

        static (N X, N Y) Center<A>(ReadOnlySpan<(N X, N Y)> positions, ReadOnlySpan<N> masses)
            where A : INumberBase<A>
        {
            var (sum, mass) = SystemSpans.MassWeighted<N, A>(positions, masses);
            return (N.CreateTruncating(sum.X / mass), N.CreateTruncating(sum.Y / mass));
        }
    }

    /// <summary> Center of mass of points in space, <c>sum(m * r) / sum(m)</c>. </summary>
    /// <param name="positions"> Positions of the points. </param>
    /// <param name="masses"> Masses of the points, as many as there are positions. </param>
    public static (N X, N Y, N Z) FromPositions<N>(ReadOnlySpan<(N X, N Y, N Z)> positions, ReadOnlySpan<N> masses)
        where N : INumberBase<N>
    {
        return NarrowFloat.Is<N>() ? Center<double>(positions, masses) : Center<N>(positions, masses);

        static (N X, N Y, N Z) Center<A>(ReadOnlySpan<(N X, N Y, N Z)> positions, ReadOnlySpan<N> masses)
            where A : INumberBase<A>
        {
            var (sum, mass) = SystemSpans.MassWeighted<N, A>(positions, masses);
            return (N.CreateTruncating(sum.X / mass), N.CreateTruncating(sum.Y / mass), N.CreateTruncating(sum.Z / mass));
        }
    }

    /// <summary> Center of mass of two points in a plane, <c>(m1 * r1 + m2 * r2) / (m1 + m2)</c>. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N X, N Y) FromPositions<N>((N X, N Y) position1, N mass1, (N X, N Y) position2, N mass2)
        where N : INumberBase<N>
    {
        if (NarrowFloat.Is<N>())
            return FromPositions<N>([position1, position2], [mass1, mass2]);

        N mass = mass1 + mass2;
        return (((position1.X * mass1) + (position2.X * mass2)) / mass, ((position1.Y * mass1) + (position2.Y * mass2)) / mass);
    }

    /// <summary> Center of mass of two points in space, <c>(m1 * r1 + m2 * r2) / (m1 + m2)</c>. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N X, N Y, N Z) FromPositions<N>((N X, N Y, N Z) position1, N mass1, (N X, N Y, N Z) position2, N mass2)
        where N : INumberBase<N>
    {
        if (NarrowFloat.Is<N>())
            return FromPositions<N>([position1, position2], [mass1, mass2]);

        N mass = mass1 + mass2;
        return (
            ((position1.X * mass1) + (position2.X * mass2)) / mass,
            ((position1.Y * mass1) + (position2.Y * mass2)) / mass,
            ((position1.Z * mass1) + (position2.Z * mass2)) / mass);
    }

    /// <summary> Velocity of the center of mass of points in a plane, <c>sum(m * v) / sum(m)</c>. </summary>
    /// <param name="velocities"> Velocities of the points. </param>
    /// <param name="masses"> Masses of the points, as many as there are velocities. </param>
    public static (N X, N Y) Velocity<N>(ReadOnlySpan<(N X, N Y)> velocities, ReadOnlySpan<N> masses)
        where N : INumberBase<N>
        =>
        FromPositions(velocities, masses);

    /// <summary> Velocity of the center of mass of points in space, <c>sum(m * v) / sum(m)</c>. </summary>
    /// <param name="velocities"> Velocities of the points. </param>
    /// <param name="masses"> Masses of the points, as many as there are velocities. </param>
    public static (N X, N Y, N Z) Velocity<N>(ReadOnlySpan<(N X, N Y, N Z)> velocities, ReadOnlySpan<N> masses)
        where N : INumberBase<N>
        =>
        FromPositions(velocities, masses);
}
