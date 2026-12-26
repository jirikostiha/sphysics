using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry2D;
using SPhysics.Mechanics;

namespace SPhysics;

/// <summary> Physics of a flat rectangular plate of uniform density, as members of <see cref="Rectangle.Region"/>. </summary>
public static class RectangleRegionPhysics
{
    extension(Rectangle.Region)
    {
        /// <inheritdoc cref="MassFormulas"/>
        public static MassFormulas Mass => default;

        /// <inheritdoc cref="MomentOfInertiaFormulas"/>
        public static MomentOfInertiaFormulas MomentOfInertia => default;

        /// <inheritdoc cref="GravitationalIntensityFormulas"/>
        public static GravitationalIntensityFormulas GravitationalIntensity => default;

        /// <inheritdoc cref="GravitationalPotentialFormulas"/>
        public static GravitationalPotentialFormulas GravitationalPotential => default;
    }

    /// <summary> Mass of a rectangular plate. </summary>
    public readonly struct MassFormulas
    {
        /// <summary> Mass of a plate of the density and the edges. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromDensity<N>(N density, N a, N b)
            where N : INumberBase<N>
            => Mass.FromVolume(Rectangle.Region.Area.FromEdges(a, b), density);
    }

    /// <summary> Moment of inertia of a rectangular plate about the axis through its centre, perpendicular to it. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/List_of_moments_of_inertia">wikipedia</a></remarks>
    public readonly struct MomentOfInertiaFormulas
    {
        /// <summary> The mass times the sum of the squared edges, over twelve. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N a, N b)
            where N : INumberBase<N>
        {
            if (NarrowFloat.Is<N>())
                return N.CreateTruncating(FromMass(double.CreateTruncating(mass), double.CreateTruncating(a), double.CreateTruncating(b)));

            return mass * (a * a + b * b) / N.CreateChecked(12);
        }

        /// <summary> Moment of inertia of a plate of the density and the edges. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromDensity<N>(N density, N a, N b)
            where N : INumberBase<N>
            => FromMass(Rectangle.Region.Mass.FromDensity(density, a, b), a, b);
    }

    /// <summary> Gravitational field of a thin rectangular plate in its own plane, in closed form. </summary>
    /// <remarks>
    /// The Newtonian pull, inverse to the square of the distance, of a plate of uniform surface density, integrated over
    /// it. The field grows without bound, as the logarithm of the distance, toward an edge of the plate. Far from it the
    /// multipole expansion takes over, as with <see cref="CuboidRegionPhysics.GravitationalIntensityFormulas"/>.
    /// </remarks>
    public readonly struct GravitationalIntensityFormulas
    {
        /// <summary>
        /// Intensity at <paramref name="point"/> in the plane of the plate, pointing to its mass; the point is taken from
        /// the centre of the plate, along the edges a and b.
        /// </summary>
        /// <param name="mass"> Mass of the plate. </param>
        /// <param name="a"> Edge along the first axis, positive. </param>
        /// <param name="b"> Edge along the second axis, positive. </param>
        /// <param name="point"> Point of the intensity, from the centre of the plate. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        public (N X, N Y) FromMass<N>(N mass, N a, N b, (N X, N Y) point, N gravitationalConstant)
            where N : IFloatingPointIeee754<N>
        {
            if (CornerSums.IsFar(point.X * point.X + point.Y * point.Y, a * a + b * b))
            {
                var far = CornerSums.FarIntensity(mass, CornerSums.Quadrupole(a, b, N.Zero), (point.X, point.Y, N.Zero), gravitationalConstant);
                return (far.X, far.Y);
            }

            N u0 = CornerSums.Offset(0, a, point.X);
            N u1 = CornerSums.Offset(1, a, point.X);
            N v0 = CornerSums.Offset(0, b, point.Y);
            N v1 = CornerSums.Offset(1, b, point.Y);
            N x = CornerSums.LogDifference(u1, v0, v1) - CornerSums.LogDifference(u0, v0, v1);
            N y = CornerSums.LogDifference(v1, u0, u1) - CornerSums.LogDifference(v0, u0, u1);
            N scale = -gravitationalConstant * mass / Rectangle.Region.Area.FromEdges(a, b);
            return (scale * x, scale * y);
        }
    }

    /// <summary> Gravitational potential of a thin rectangular plate in its own plane, in closed form. </summary>
    /// <remarks> See <see cref="GravitationalIntensityFormulas"/>; the potential stays finite on the edges. </remarks>
    public readonly struct GravitationalPotentialFormulas
    {
        /// <summary> Potential at <paramref name="point"/> in the plane of the plate, taken from its centre, along the edges a and b. </summary>
        /// <param name="mass"> Mass of the plate. </param>
        /// <param name="a"> Edge along the first axis, positive. </param>
        /// <param name="b"> Edge along the second axis, positive. </param>
        /// <param name="point"> Point of the potential, from the centre of the plate. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        public N FromMass<N>(N mass, N a, N b, (N X, N Y) point, N gravitationalConstant)
            where N : IFloatingPointIeee754<N>
        {
            if (CornerSums.IsFar(point.X * point.X + point.Y * point.Y, a * a + b * b))
                return CornerSums.FarPotential(mass, CornerSums.Quadrupole(a, b, N.Zero), (point.X, point.Y, N.Zero), gravitationalConstant);

            N sum = N.Zero;
            for (int i = 0; i < 2; i++)
            {
                N u = CornerSums.Offset(i, a, point.X);
                for (int j = 0; j < 2; j++)
                {
                    N v = CornerSums.Offset(j, b, point.Y);
                    N r = N.Sqrt(u * u + v * v);
                    // plus at the corners at the near or the far ends of both edges
                    sum += CornerSums.Sign<N>(i + j + 1) * (CornerSums.TimesLog(u, v, r, u * u) + CornerSums.TimesLog(v, u, r, v * v));
                }
            }

            return -gravitationalConstant * mass / Rectangle.Region.Area.FromEdges(a, b) * sum;
        }
    }
}
