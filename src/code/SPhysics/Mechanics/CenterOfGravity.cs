using System.Numerics;

namespace SPhysics.Mechanics;

/// <summary>Center of gravity.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Center_of_mass#Center_of_gravity">wikipedia</a></remarks>
public static class CenterOfGravity
{
    /// <summary> Center of gravity of points in a plane, each weighted by its weight <c>m * g</c>. </summary>
    /// <param name="positions"> Positions of the points. </param>
    /// <param name="masses"> Masses of the points, as many as there are positions. </param>
    /// <param name="gravities"> Gravitational acceleration at each point, as many as there are positions. </param>
    public static (N X, N Y) FromPositions<N>(ReadOnlySpan<(N X, N Y)> positions, ReadOnlySpan<N> masses, ReadOnlySpan<N> gravities)
        where N : INumberBase<N>
    {
        SystemSpans.RequireLengths(positions.Length, masses.Length, gravities.Length);

        // the moment of the weight of a star about the origin leaves float
        return NarrowFloat.Is<N>() ? Center<double>(positions, masses, gravities) : Center<N>(positions, masses, gravities);

        static (N X, N Y) Center<A>(ReadOnlySpan<(N X, N Y)> positions, ReadOnlySpan<N> masses, ReadOnlySpan<N> gravities)
            where A : INumberBase<A>
        {
            A totalWeight = A.Zero;
            A x = A.Zero;
            A y = A.Zero;

            for (int i = 0; i < positions.Length; i++)
            {
                A weight = A.CreateTruncating(masses[i]) * A.CreateTruncating(gravities[i]);

                totalWeight += weight;
                x += A.CreateTruncating(positions[i].X) * weight;
                y += A.CreateTruncating(positions[i].Y) * weight;
            }

            return (N.CreateTruncating(x / totalWeight), N.CreateTruncating(y / totalWeight));
        }
    }
}
