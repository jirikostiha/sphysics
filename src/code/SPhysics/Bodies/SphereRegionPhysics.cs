using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Functions1;
using SMath.Geometry3D;
using SPhysics.Fluids;
using SPhysics.Mechanics;
using SPhysics.Thermodynamics;

namespace SPhysics;

/// <summary> Physics of a solid ball of uniform density, as members of <see cref="Sphere.Region"/>. </summary>
public static class SphereRegionPhysics
{
    extension(Sphere.Region)
    {
        /// <inheritdoc cref="MassFormulas"/>
        public static MassFormulas Mass => default;

        /// <inheritdoc cref="RadiusFormulas"/>
        public static RadiusFormulas Radius => default;

        /// <inheritdoc cref="MomentOfInertiaFormulas"/>
        public static MomentOfInertiaFormulas MomentOfInertia => default;

        /// <inheritdoc cref="CentralPressureFormulas"/>
        public static CentralPressureFormulas CentralPressure => default;

        /// <inheritdoc cref="PressureFormulas"/>
        public static PressureFormulas Pressure => default;

        /// <inheritdoc cref="GravitationalEnergyFormulas"/>
        public static GravitationalEnergyFormulas GravitationalEnergy => default;

        /// <inheritdoc cref="GravitationalIntensityFormulas"/>
        public static GravitationalIntensityFormulas GravitationalIntensity => default;

        /// <inheritdoc cref="GravitationalPotentialFormulas"/>
        public static GravitationalPotentialFormulas GravitationalPotential => default;

        /// <inheritdoc cref="SurfaceGravityFormulas"/>
        public static SurfaceGravityFormulas SurfaceGravity => default;

        /// <inheritdoc cref="EscapeVelocityFormulas"/>
        public static EscapeVelocityFormulas EscapeVelocity => default;

        /// <inheritdoc cref="DragCoefficients"/>
        public static DragCoefficients DragCoefficient => default;

        /// <inheritdoc cref="EquilibriumTemperatureFormulas"/>
        public static EquilibriumTemperatureFormulas EquilibriumTemperature => default;

        /// <inheritdoc cref="LoveNumberFormulas"/>
        public static LoveNumberFormulas LoveNumber => default;
    }

    /// <summary> Mass of a solid ball. </summary>
    public readonly struct MassFormulas
    {
        /// <summary> Mass of a ball of the density and the radius. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromDensity<N>(N density, N radius)
            where N : IFloatingPointConstants<N>
            => Mass.FromVolume(Sphere.Region.Volume.FromRadius(radius), density);
    }

    /// <summary> Radius of a solid ball. </summary>
    public readonly struct RadiusFormulas
    {
        /// <summary> Radius of a ball of the mass and the density; the inverse of <see cref="MassFormulas.FromDensity{N}"/>. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N density)
            where N : IRootFunctions<N>
            => Sphere.Radius.FromVolume(Volume.FromMass(mass, density));

        /// <summary>
        /// Schwarzschild radius of a mass, <c>2 * G * m / c^2</c>: the radius of the event horizon of a non-rotating black
        /// hole, and of the ball a mass has to be compressed into to become one.
        /// </summary>
        /// <remarks>
        /// <a href="https://en.wikipedia.org/wiki/Schwarzschild_radius">wikipedia</a>.
        /// The radius at which <see cref="CelestialMechanics.EscapeVelocity"/> reaches the speed of light.
        /// </remarks>
        /// <param name="mass"> Mass of the body. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        /// <param name="speedOfLight"> Speed of light, in the real world <see cref="SpeedOfLight.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N Schwarzschild<N>(N mass, N gravitationalConstant, N speedOfLight)
            where N : INumberBase<N>
            => N.CreateTruncating(2) * gravitationalConstant * mass / (speedOfLight * speedOfLight);
    }

    /// <summary> Moment of inertia of a solid ball about any axis through its centre. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/List_of_moments_of_inertia">wikipedia</a></remarks>
    public readonly struct MomentOfInertiaFormulas
    {
        /// <summary> Two fifths of the mass times the squared radius. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N radius)
            where N : INumberBase<N>
        {
            if (NarrowFloat.Is<N>())
                return N.CreateTruncating(FromMass(double.CreateTruncating(mass), double.CreateTruncating(radius)));

            return mass * radius * radius / N.CreateChecked(5) * N.CreateChecked(2);
        }

        /// <summary> Moment of inertia of a ball of the density and the radius. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromDensity<N>(N density, N radius)
            where N : IFloatingPointConstants<N>
            => FromMass(Sphere.Region.Mass.FromDensity(density, radius), radius);
    }

    /// <summary> Pressure at the centre of a self-gravitating ball. </summary>
    public readonly struct CentralPressureFormulas
    {
        /// <summary>Pressure at the center of a self-gravitating sphere of uniform density, P = 3 G M^2 / (8 pi R^4).</summary>
        /// <remarks>
        /// Follows from the hydrostatic equilibrium dP/dr = -G m(r) rho / r^2 integrated from the surface, where
        /// m(r) = 4/3 pi rho r^3, giving P = 2/3 pi G rho^2 R^2, the same value.
        /// Holds for a non-rotating, Newtonian sphere in hydrostatic equilibrium with constant density.
        /// Real bodies are denser towards the center, so their central pressure is higher: the Earth reaches about
        /// 364 GPa against 170 GPa of the uniform sphere, the Sun 26.5 PPa against 0.13 PPa. Treat the result as a lower bound.
        /// <a href="https://en.wikipedia.org/wiki/Hydrostatic_equilibrium">wikipedia</a>,
        /// <a href="https://home.strw.leidenuniv.nl/~keller/Teaching/Planets_2010/Planets2010_E04.pdf">derivation for a constant-density planet</a>,
        /// <a href="https://tohline.education/SelfGravitatingFluids/index.php/SSC/VirialEquilibrium/UniformDensity">uniform-density sphere</a>,
        /// <a href="https://en.wikipedia.org/wiki/Solar_core">central pressure of the Sun</a>,
        /// <a href="https://www.jamstec.go.jp/e/about/press_release/archive/2010/20100405.pdf">central pressure of the Earth</a>
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N radius, N gravitationalConstant)
            where N : IFloatingPointConstants<N>
        {
            N squaredRadius = radius * radius;
            N massOverSquaredRadius = mass / squaredRadius;
            return N.CreateTruncating(3) * gravitationalConstant / (N.CreateTruncating(8) * N.Pi) * massOverSquaredRadius * massOverSquaredRadius;
        }
    }

    /// <summary> Pressure inside a self-gravitating ball in hydrostatic equilibrium, by the distance from its centre. </summary>
    public readonly struct PressureFormulas
    {
        /// <summary>
        /// Pressure at a distance from the centre of a self-gravitating sphere of uniform density,
        /// <c>P = 3 G M^2 / (8 pi R^4) * (1 - r^2 / R^2)</c>.
        /// </summary>
        /// <remarks>
        /// The hydrostatic equilibrium <c>dP/dr = -G m(r) rho / r^2</c> integrated from the surface, where the pressure is zero;
        /// at the centre it is <see cref="CentralPressureFormulas.FromMass{N}"/>.
        /// <a href="https://en.wikipedia.org/wiki/Hydrostatic_equilibrium">wikipedia</a>
        /// </remarks>
        /// <param name="mass"> Mass of the sphere, above zero. </param>
        /// <param name="radius"> Radius of the sphere, above zero. </param>
        /// <param name="distance"> Distance from the centre, from zero to the radius. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N radius, N distance, N gravitationalConstant)
            where N : IFloatingPointConstants<N>
            => Sphere.Region.CentralPressure.FromMass(mass, radius, gravitationalConstant) * (N.One - (distance * distance / (radius * radius)));

        /// <summary>
        /// Pressure that a spherical layer of uniform density adds at a distance within it, the weight of the layer above that
        /// distance: <c>P = G rho [(m_a - 4/3 pi rho a^3) (1/r - 1/b) + 2/3 pi rho (b^2 - r^2)]</c>.
        /// </summary>
        /// <remarks>
        /// The hydrostatic equilibrium <c>dP/dr = -G m(r) rho / r^2</c> integrated from the outer radius <c>b</c> of the layer down
        /// to <c>r</c>, with <c>m(r) = m_a + 4/3 pi rho (r^3 - a^3)</c>, where <c>m_a</c> is the mass inside its inner radius
        /// <c>a</c>. Add the pressure at the outer radius for the absolute one; stacked from the surface in, the layers give the
        /// pressure of any ball whose density is uniform in each layer. One layer from the centre to the surface is
        /// <see cref="FromMass{N}"/>.
        /// <a href="https://en.wikipedia.org/wiki/Hydrostatic_equilibrium">wikipedia</a>
        /// </remarks>
        /// <param name="density"> Density of the layer, zero or above. </param>
        /// <param name="innerMass"> Mass inside the inner radius, zero or above. </param>
        /// <param name="innerRadius"> Inner radius of the layer, zero or above. </param>
        /// <param name="outerRadius"> Outer radius of the layer, above the inner radius. </param>
        /// <param name="distance"> Distance from the centre, from the inner to the outer radius; above zero unless the layer starts at the centre. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromDensity<N>(N density, N innerMass, N innerRadius, N outerRadius, N distance, N gravitationalConstant)
            where N : IFloatingPointConstants<N>
        {
            // The point mass the inner part acts as, beyond the material of this density it would hold; zero for a layer that
            // starts at the centre, where 1/r is infinite.
            N pointMass = innerMass - Sphere.Region.Mass.FromDensity(density, innerRadius);
            N fromPointMass = pointMass == N.Zero ? N.Zero : pointMass * ((N.One / distance) - (N.One / outerRadius));
            N fromOwnMass = N.CreateTruncating(2) / N.CreateTruncating(3) * N.Pi * density * ((outerRadius * outerRadius) - (distance * distance));
            return gravitationalConstant * density * (fromPointMass + fromOwnMass);
        }
    }

    /// <summary> Gravitational self energy of a ball. </summary>
    public readonly struct GravitationalEnergyFormulas
    {
        /// <summary>
        /// Gravitational self energy of a uniform sphere, <c>-3/5 * G * m^2 / r</c>: the potential energy
        /// its own gravity holds. Its magnitude is the gravitational binding energy, the work needed to
        /// disperse the sphere to infinity.
        /// </summary>
        /// <remarks><a href="https://en.wikipedia.org/wiki/Gravitational_binding_energy">wikipedia</a></remarks>
        /// <typeparam name="N"> Number type </typeparam>
        /// <param name="mass"> Mass of the sphere. </param>
        /// <param name="radius"> Radius of the sphere. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N radius, N gravitationalConstant)
            where N : INumberBase<N>
            =>
            -(N.CreateChecked(3) * (gravitationalConstant * mass) / N.CreateChecked(5)) * (mass / radius);
    }

    /// <summary> Gravitational field of a ball, inside it and around it. </summary>
    /// <remarks>
    /// By the shell theorem the ball attracts from outside as a point of its mass at its centre, and from inside only by
    /// the mass nearer to the centre, <c>m * (r / R)^3</c>.
    /// <a href="https://en.wikipedia.org/wiki/Shell_theorem">wikipedia</a>
    /// </remarks>
    public readonly struct GravitationalIntensityFormulas
    {
        /// <summary>
        /// Intensity at <paramref name="distance"/> from the centre, pointing to it: <c>-G * m * r / R^3</c> inside,
        /// <c>-G * m / r^2</c> outside; both give <c>-G * m / R^2</c> on the surface.
        /// </summary>
        /// <param name="mass"> Mass of the ball. </param>
        /// <param name="radius"> Radius of the ball. </param>
        /// <param name="distance"> Distance from the centre of the ball. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N radius, N distance, N gravitationalConstant)
            where N : INumber<N>
            =>
            distance < radius
                ? -gravitationalConstant * mass * distance / (radius * radius * radius)
                : SPhysics.Gravitation.GravitationalIntensity.FromMass(mass, distance, gravitationalConstant);
    }

    /// <summary> Gravitational potential of a ball, inside it and around it. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Gravitational_potential">wikipedia</a></remarks>
    public readonly struct GravitationalPotentialFormulas
    {
        /// <summary>
        /// Potential at <paramref name="distance"/> from the centre: <c>-G * m * (3 R^2 - r^2) / (2 R^3)</c> inside,
        /// <c>-G * m / r</c> outside; both give <c>-G * m / R</c> on the surface, and the centre lies 1.5 times deeper.
        /// </summary>
        /// <param name="mass"> Mass of the ball. </param>
        /// <param name="radius"> Radius of the ball. </param>
        /// <param name="distance"> Distance from the centre of the ball. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N radius, N distance, N gravitationalConstant)
            where N : INumber<N>
        {
            if (!(distance < radius))
                return SPhysics.Gravitation.GravitationalPotential.FromMass(mass, distance, gravitationalConstant);

            if (NarrowFloat.Is<N>())
                return N.CreateTruncating(FromMass(double.CreateTruncating(mass), double.CreateTruncating(radius), double.CreateTruncating(distance), double.CreateTruncating(gravitationalConstant)));

            return -gravitationalConstant * mass * ((N.CreateTruncating(3) * radius * radius) - (distance * distance))
                / (N.CreateTruncating(2) * radius * radius * radius);
        }
    }

    /// <summary> Gravity on the surface of a ball. </summary>
    public readonly struct SurfaceGravityFormulas
    {
        /// <summary> Magnitude of the acceleration on the surface, <c>G * m / R^2</c>; <see cref="GravitationalIntensityFormulas.FromMass{N}"/> on the surface, without its sign. </summary>
        /// <remarks><a href="https://en.wikipedia.org/wiki/Surface_gravity">wikipedia</a></remarks>
        /// <param name="mass"> Mass of the ball. </param>
        /// <param name="radius"> Radius of the ball, above zero. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N radius, N gravitationalConstant)
            where N : INumberBase<N>
            => gravitationalConstant * mass / (radius * radius);
    }

    /// <summary> Speed needed to leave a ball for good. </summary>
    public readonly struct EscapeVelocityFormulas
    {
        /// <summary> Escape velocity from the surface, <c>sqrt(2 * G * m / R)</c>: <see cref="CelestialMechanics.EscapeVelocity"/> at the radius. </summary>
        /// <remarks><a href="https://en.wikipedia.org/wiki/Escape_velocity">wikipedia</a></remarks>
        /// <param name="mass"> Mass of the ball. </param>
        /// <param name="radius"> Radius of the ball, above zero. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N radius, N gravitationalConstant)
            where N : IRootFunctions<N>
            => CelestialMechanics.EscapeVelocity.FromMass(mass, radius, gravitationalConstant);
    }

    /// <summary> Drag coefficients of a ball in real world, the input of <see cref="DragForce.InFluid{N}"/>. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Drag_coefficient">wikipedia</a>, whose 0.47 of the rough sphere is 0.40 in its source,
    /// <a href="https://web.archive.org/web/20070715171817/http://aerodyn.org/Drag/tables.html">the table of shapes</a>.
    /// </remarks>
    public readonly struct DragCoefficients
    {
        /// <summary> Smooth sphere at the Reynolds number 10^6. </summary>
        public double Smooth => 0.1;

        /// <summary> Rough sphere at the Reynolds number 10^6. </summary>
        public double Rough => 0.4;
    }

    /// <summary> Equilibrium temperature of a fast rotating ball under the radiation of a distant source. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Planetary_equilibrium_temperature">wikipedia</a></remarks>
    public readonly struct EquilibriumTemperatureFormulas
    {
        /// <summary>
        /// The ball absorbs over its cross section and re-radiates as a black body over its whole surface, four times larger:
        /// T = ((1 - albedo) * E / (4 * sigma))^(1/4).
        /// </summary>
        /// <param name="irradiance"> Irradiance of the source at the ball. </param>
        /// <param name="albedo"> Share of the radiation reflected back. </param>
        /// <param name="stefanBoltzmannConstant"> Stefan-Boltzmann constant, <see cref="ThermalRadiation.StefanBoltzmannConstant"/> in real world. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromIrradiance<N>(N irradiance, N albedo, N stefanBoltzmannConstant)
            where N : IRootFunctions<N>
            => Temperature.FromPower((N.One - albedo) * irradiance, N.CreateTruncating(4), N.One, stefanBoltzmannConstant);

        /// <summary>
        /// Under a star radiating as a black body, <c>T = T* * (1 - albedo)^(1/4) * sqrt(R* / (2 * d))</c>; the same as
        /// <see cref="FromIrradiance{N}"/> with the irradiance of the star at the distance.
        /// </summary>
        /// <remarks> Needs no Stefan-Boltzmann constant and never raises a temperature to the fourth power. </remarks>
        /// <param name="starTemperature"> Effective temperature of the star. </param>
        /// <param name="starRadius"> Radius of the star. </param>
        /// <param name="distance"> Distance of the ball from the centre of the star. </param>
        /// <param name="albedo"> Share of the radiation reflected back. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromStellarTemperature<N>(N starTemperature, N starRadius, N distance, N albedo)
            where N : IRootFunctions<N>
            => starTemperature * Root4.Eval(N.One - albedo) * N.Sqrt(starRadius / (N.CreateTruncating(2) * distance));
    }

    /// <summary> Love number k2 of a ball, the measure of its tidal deformation. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Love_number">wikipedia</a></remarks>
    public readonly struct LoveNumberFormulas
    {
        /// <summary>
        /// Love number k2 of a homogeneous elastic ball, <c>1.5 / (1 + 19 * mu / (2 * rho * g * R))</c>, where g is its surface gravity.
        /// </summary>
        /// <remarks>
        /// <a href="https://en.wikipedia.org/wiki/Tidal_locking#Timescale">wikipedia</a>.
        /// A fluid ball, zero rigidity, has 1.5. The rigidity of a rocky body is about 3e10 Pa, of an icy one about 4e9 Pa.
        /// Real bodies are denser towards the centre, so the result is a rough estimate.
        /// </remarks>
        /// <param name="rigidity"> Rigidity, the shear modulus, of the ball. </param>
        /// <param name="density"> Density of the ball. </param>
        /// <param name="radius"> Radius of the ball. </param>
        /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromRigidity<N>(N rigidity, N density, N radius, N gravitationalConstant)
            where N : IFloatingPointConstants<N>
        {
            N surfaceGravity = Sphere.Region.SurfaceGravity.FromMass(Sphere.Region.Mass.FromDensity(density, radius), radius, gravitationalConstant);
            return N.CreateTruncating(1.5)
                / (N.One + N.CreateTruncating(19) * rigidity / (N.CreateTruncating(2) * density * surfaceGravity * radius));
        }
    }
}
