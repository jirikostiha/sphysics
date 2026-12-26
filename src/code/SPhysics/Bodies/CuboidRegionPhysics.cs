using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry3D;
using SPhysics.Mechanics;

namespace SPhysics;

/// <summary> Physics of a solid box of uniform density, as members of <see cref="Cuboid.Region"/>. </summary>
public static class CuboidRegionPhysics
{
    extension(Cuboid.Region)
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

    /// <summary> Mass of a solid box. </summary>
    public readonly struct MassFormulas
    {
        /// <summary> Mass of a box of the density and the edges. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromDensity<N>(N density, N a, N b, N c)
            where N : INumberBase<N>
            => Mass.FromVolume(Cuboid.Region.Volume.FromEdges(a, b, c), density);
    }

    /// <summary> Moments of inertia of a solid box about the axes through its centre, parallel to the edges a, b and c. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/List_of_moments_of_inertia">wikipedia</a></remarks>
    public readonly struct MomentOfInertiaFormulas
    {
        /// <summary> About each axis, the mass times the sum of the other two squared edges, over twelve. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public (N A, N B, N C) FromMass<N>(N mass, N a, N b, N c)
            where N : INumberBase<N>
        {
            if (NarrowFloat.Is<N>())
            {
                var (aboutA, aboutB, aboutC) = FromMass(double.CreateTruncating(mass), double.CreateTruncating(a), double.CreateTruncating(b), double.CreateTruncating(c));
                return (N.CreateTruncating(aboutA), N.CreateTruncating(aboutB), N.CreateTruncating(aboutC));
            }

            N twelve = N.CreateChecked(12);
            return (mass * (b * b + c * c) / twelve, mass * (a * a + c * c) / twelve, mass * (a * a + b * b) / twelve);
        }

        /// <summary> Moments of inertia of a box of the density and the edges. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public (N A, N B, N C) FromDensity<N>(N density, N a, N b, N c)
            where N : INumberBase<N>
            => FromMass(Cuboid.Region.Mass.FromDensity(density, a, b, c), a, b, c);
    }

    /// <summary> Gravitational field of a box, around it and inside it, in closed form. </summary>
    /// <remarks>
    /// The field of a rectangular prism of uniform density, as geophysics computes the gravity of terrain and of bodies of
    /// ore: <a href="https://doi.org/10.1007/s001900000116">Nagy, Papp and Benedek (2000), The gravitational potential and
    /// its derivatives for the prism</a>. A logarithm of a negative offset is taken in the form that does not cancel.
    /// Far from the box, where the terms of the corners cancel to the last digits, the multipole expansion up to the
    /// quadrupole takes over: beyond about fifty diagonals of the box for a double, where it differs from the closed form by
    /// a few billionths, and beyond about four for a float.
    /// </remarks>
    public readonly struct GravitationalIntensityFormulas
    {
        /// <summary>
        /// Intensity at <paramref name="point"/>, pointing to the mass of the box; the point is taken from the centre
        /// of the box, along the edges a, b and c.
        /// </summary>
        /// <param name="mass"> Mass of the box. </param>
        /// <param name="a"> Edge along the first axis, positive. </param>
        /// <param name="b"> Edge along the second axis, positive. </param>
        /// <param name="c"> Edge along the third axis, positive. </param>
        /// <param name="point"> Point of the intensity, from the centre of the box. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        public (N X, N Y, N Z) FromMass<N>(N mass, N a, N b, N c, (N X, N Y, N Z) point, N gravitationalConstant)
            where N : IFloatingPointIeee754<N>
        {
            if (CornerSums.IsFar(point.X * point.X + point.Y * point.Y + point.Z * point.Z, a * a + b * b + c * c))
                return CornerSums.FarIntensity(mass, CornerSums.Quadrupole(a, b, c), point, gravitationalConstant);

            var (x, y, z) = (N.Zero, N.Zero, N.Zero);
            for (int i = 0; i < 2; i++)
            {
                N u = CornerSums.Offset(i, a, point.X);
                for (int j = 0; j < 2; j++)
                {
                    N v = CornerSums.Offset(j, b, point.Y);
                    for (int k = 0; k < 2; k++)
                    {
                        N w = CornerSums.Offset(k, c, point.Z);
                        N r = N.Sqrt(u * u + v * v + w * w);
                        N sign = CornerSums.Sign<N>(i + j + k);
                        // each logarithm belongs to the edge along its axis and serves both components across it
                        N logU = CornerSums.LogOfSum(u, r, v * v + w * w);
                        N logV = CornerSums.LogOfSum(v, r, u * u + w * w);
                        N logW = CornerSums.LogOfSum(w, r, u * u + v * v);
                        x += sign * (CornerSums.Times(v, logW) + CornerSums.Times(w, logV) - CornerSums.TimesAtan(u, v * w, u, r));
                        y += sign * (CornerSums.Times(w, logU) + CornerSums.Times(u, logW) - CornerSums.TimesAtan(v, w * u, v, r));
                        z += sign * (CornerSums.Times(u, logV) + CornerSums.Times(v, logU) - CornerSums.TimesAtan(w, u * v, w, r));
                    }
                }
            }

            N scale = -gravitationalConstant * mass / Cuboid.Region.Volume.FromEdges(a, b, c);
            return (scale * x, scale * y, scale * z);
        }
    }

    /// <summary> Gravitational potential of a box, around it and inside it, in closed form. </summary>
    /// <remarks> See <see cref="GravitationalIntensityFormulas"/>. </remarks>
    public readonly struct GravitationalPotentialFormulas
    {
        /// <summary> Potential at <paramref name="point"/>, taken from the centre of the box, along the edges a, b and c. </summary>
        /// <param name="mass"> Mass of the box. </param>
        /// <param name="a"> Edge along the first axis, positive. </param>
        /// <param name="b"> Edge along the second axis, positive. </param>
        /// <param name="c"> Edge along the third axis, positive. </param>
        /// <param name="point"> Point of the potential, from the centre of the box. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        public N FromMass<N>(N mass, N a, N b, N c, (N X, N Y, N Z) point, N gravitationalConstant)
            where N : IFloatingPointIeee754<N>
        {
            if (CornerSums.IsFar(point.X * point.X + point.Y * point.Y + point.Z * point.Z, a * a + b * b + c * c))
                return CornerSums.FarPotential(mass, CornerSums.Quadrupole(a, b, c), point, gravitationalConstant);

            N half = N.One / N.CreateTruncating(2);
            N sum = N.Zero;
            for (int i = 0; i < 2; i++)
            {
                N u = CornerSums.Offset(i, a, point.X);
                for (int j = 0; j < 2; j++)
                {
                    N v = CornerSums.Offset(j, b, point.Y);
                    for (int k = 0; k < 2; k++)
                    {
                        N w = CornerSums.Offset(k, c, point.Z);
                        N r = N.Sqrt(u * u + v * v + w * w);
                        sum += CornerSums.Sign<N>(i + j + k) * (
                            CornerSums.TimesLog(u * v, w, r, u * u + v * v)
                            + CornerSums.TimesLog(v * w, u, r, v * v + w * w)
                            + CornerSums.TimesLog(w * u, v, r, u * u + w * w)
                            - CornerSums.TimesAtan(half * u * u, v * w, u, r)
                            - CornerSums.TimesAtan(half * v * v, w * u, v, r)
                            - CornerSums.TimesAtan(half * w * w, u * v, w, r));
                    }
                }
            }

            return -gravitationalConstant * mass / Cuboid.Region.Volume.FromEdges(a, b, c) * sum;
        }
    }
}
