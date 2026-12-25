using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry3D;
using SPhysics.Mechanics;

namespace SPhysics;

/// <summary> Physics of a thick spherical shell of uniform density, a ball with a centred spherical cavity, as members of <see cref="SphericalShell.Region"/>. </summary>
public static class SphericalShellRegionPhysics
{
    extension(SphericalShell.Region)
    {
        /// <inheritdoc cref="MassFormulas"/>
        public static MassFormulas Mass => default;

        /// <inheritdoc cref="MomentOfInertiaFormulas"/>
        public static MomentOfInertiaFormulas MomentOfInertia => default;

        /// <inheritdoc cref="GravitationalEnergyFormulas"/>
        public static GravitationalEnergyFormulas GravitationalEnergy => default;

        /// <inheritdoc cref="GravitationalIntensityFormulas"/>
        public static GravitationalIntensityFormulas GravitationalIntensity => default;

        /// <inheritdoc cref="GravitationalPotentialFormulas"/>
        public static GravitationalPotentialFormulas GravitationalPotential => default;
    }

    /// <summary> Mass of a spherical shell. </summary>
    public readonly struct MassFormulas
    {
        /// <summary> Mass of a shell of the density and the radii. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromDensity<N>(N density, N innerRadius, N outerRadius)
            where N : IFloatingPointConstants<N>
            => Mass.FromVolume(SphericalShell.Region.Volume.FromRadii(innerRadius, outerRadius), density);
    }

    /// <summary> Moment of inertia of a spherical shell about any axis through its centre. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/List_of_moments_of_inertia">wikipedia</a></remarks>
    public readonly struct MomentOfInertiaFormulas
    {
        /// <summary> Two fifths of the mass times (r2^5 - r1^5) / (r2^3 - r1^3). </summary>
        /// <remarks>
        /// Evaluated with the common factor r2 - r1 cancelled, so a thin shell keeps its precision and an infinitely thin one,
        /// both radii equal, gives the hollow sphere 2/3 m r^2 instead of 0 / 0. An inner radius of zero gives the solid ball.
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N innerRadius, N outerRadius)
            where N : INumberBase<N>
        {
            if (NarrowFloat.Is<N>())
                return N.CreateTruncating(FromMass(double.CreateTruncating(mass), double.CreateTruncating(innerRadius), double.CreateTruncating(outerRadius)));

            N r1 = innerRadius;
            N r2 = outerRadius;
            N r1Squared = r1 * r1;
            N r2Squared = r2 * r2;
            N quartics = r2Squared * r2Squared + r2Squared * r2 * r1 + r2Squared * r1Squared + r2 * r1Squared * r1 + r1Squared * r1Squared;
            N quadratics = r2Squared + r2 * r1 + r1Squared;
            return N.CreateChecked(2) * mass * quartics / (N.CreateChecked(5) * quadratics);
        }

        /// <summary> Moment of inertia of a shell of the density and the radii. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromDensity<N>(N density, N innerRadius, N outerRadius)
            where N : IFloatingPointConstants<N>
            => FromMass(SphericalShell.Region.Mass.FromDensity(density, innerRadius, outerRadius), innerRadius, outerRadius);
    }

    /// <summary> Gravitational self energy of a spherical shell. </summary>
    public readonly struct GravitationalEnergyFormulas
    {
        /// <summary>
        /// Gravitational self energy of a uniform shell,
        /// <c>-3 * G * m^2 / (5 * (r2^3 - r1^3)^2) * (r2^5 - 5/2 * r1^3 * r2^2 + 3/2 * r1^5)</c>: the potential energy its
        /// own gravity holds, its magnitude the work needed to disperse the shell to infinity.
        /// </summary>
        /// <remarks>
        /// <a href="https://en.wikipedia.org/wiki/Gravitational_binding_energy">wikipedia</a>.
        /// Evaluated with the common factor <c>(r2 - r1)^2</c> cancelled, so an infinitely thin shell, both radii equal,
        /// gives <c>-G * m^2 / (2 * r)</c> instead of 0 / 0. An inner radius of zero gives the solid ball.
        /// </remarks>
        /// <param name="mass"> Mass of the shell. </param>
        /// <param name="innerRadius"> Radius of the cavity. </param>
        /// <param name="outerRadius"> Outer radius of the shell. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N innerRadius, N outerRadius, N gravitationalConstant)
            where N : INumberBase<N>
        {
            if (NarrowFloat.Is<N>())
                return N.CreateTruncating(FromMass(double.CreateTruncating(mass), double.CreateTruncating(innerRadius), double.CreateTruncating(outerRadius), double.CreateTruncating(gravitationalConstant)));

            N r1 = innerRadius;
            N r2 = outerRadius;
            N cubics = N.CreateChecked(3) * r1 * r1 * r1 + N.CreateChecked(6) * r2 * r1 * r1
                + N.CreateChecked(4) * r2 * r2 * r1 + N.CreateChecked(2) * r2 * r2 * r2;
            N quadratics = r2 * r2 + r2 * r1 + r1 * r1;
            return -N.CreateChecked(3) * gravitationalConstant * mass * mass * cubics / (N.CreateChecked(10) * quadratics * quadratics);
        }
    }

    /// <summary> Gravitational field of a spherical shell, in its cavity, in its material and around it. </summary>
    /// <remarks>
    /// By the shell theorem the shell attracts from outside as a point of its mass at its centre, and at a distance
    /// <c>r</c> within it only by the mass nearer to the centre, <c>m * (r^3 - r1^3) / (r2^3 - r1^3)</c>; the cavity
    /// feels no field.
    /// <a href="https://en.wikipedia.org/wiki/Shell_theorem">wikipedia</a>
    /// </remarks>
    public readonly struct GravitationalIntensityFormulas
    {
        /// <summary>
        /// Intensity at <paramref name="distance"/> from the centre, pointing to it: 0 in the cavity,
        /// <c>-G * m * (r^3 - r1^3) / ((r2^3 - r1^3) * r^2)</c> in the material, <c>-G * m / r^2</c> outside.
        /// </summary>
        /// <param name="mass"> Mass of the shell. </param>
        /// <param name="innerRadius"> Radius of the cavity. </param>
        /// <param name="outerRadius"> Outer radius of the shell. </param>
        /// <param name="distance"> Distance from the centre of the shell. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N innerRadius, N outerRadius, N distance, N gravitationalConstant)
            where N : INumber<N>
        {
            if (distance >= outerRadius)
                return SPhysics.Gravitation.GravitationalIntensity.FromMass(mass, distance, gravitationalConstant);
            if (distance <= innerRadius)
                return N.Zero;

            if (NarrowFloat.Is<N>())
                return N.CreateTruncating(FromMass(double.CreateTruncating(mass), double.CreateTruncating(innerRadius), double.CreateTruncating(outerRadius), double.CreateTruncating(distance), double.CreateTruncating(gravitationalConstant)));

            N innerCube = innerRadius * innerRadius * innerRadius;
            N enclosed = mass * (distance * distance * distance - innerCube) / (outerRadius * outerRadius * outerRadius - innerCube);
            return SPhysics.Gravitation.GravitationalIntensity.FromMass(enclosed, distance, gravitationalConstant);
        }
    }

    /// <summary> Gravitational potential of a spherical shell, in its cavity, in its material and around it. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Gravitational_potential">wikipedia</a></remarks>
    public readonly struct GravitationalPotentialFormulas
    {
        /// <summary>
        /// Potential at <paramref name="distance"/> from the centre: <c>-3 * G * m * (r2^2 - r1^2) / (2 * (r2^3 - r1^3))</c>
        /// all over the cavity, <c>-G * m * ((r^3 - r1^3) / r + 3/2 * (r2^2 - r^2)) / (r2^3 - r1^3)</c> in the material,
        /// <c>-G * m / r</c> outside; continuous at both surfaces.
        /// </summary>
        /// <remarks>
        /// The cavity value is evaluated with the common factor <c>r2 - r1</c> cancelled, so an infinitely thin shell,
        /// both radii equal, gives <c>-G * m / r</c> inside instead of 0 / 0.
        /// </remarks>
        /// <param name="mass"> Mass of the shell. </param>
        /// <param name="innerRadius"> Radius of the cavity. </param>
        /// <param name="outerRadius"> Outer radius of the shell. </param>
        /// <param name="distance"> Distance from the centre of the shell. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N innerRadius, N outerRadius, N distance, N gravitationalConstant)
            where N : INumber<N>
        {
            if (distance >= outerRadius)
                return SPhysics.Gravitation.GravitationalPotential.FromMass(mass, distance, gravitationalConstant);

            if (NarrowFloat.Is<N>())
                return N.CreateTruncating(FromMass(double.CreateTruncating(mass), double.CreateTruncating(innerRadius), double.CreateTruncating(outerRadius), double.CreateTruncating(distance), double.CreateTruncating(gravitationalConstant)));

            N r1 = innerRadius;
            N r2 = outerRadius;
            N three = N.CreateTruncating(3);
            N two = N.CreateTruncating(2);
            if (distance <= innerRadius)
                return -three * gravitationalConstant * mass * (r1 + r2) / (two * (r2 * r2 + r2 * r1 + r1 * r1));

            N innerCube = r1 * r1 * r1;
            N enclosed = (distance * distance * distance - innerCube) / distance;
            N outer = three * (r2 * r2 - distance * distance) / two;
            return -gravitationalConstant * mass * (enclosed + outer) / (r2 * r2 * r2 - innerCube);
        }
    }
}
