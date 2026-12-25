using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Fluids;

namespace SPhysics.Mechanics;

/// <summary>Velocity quantity.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Velocity">wikipedia</a></remarks>
public static class Velocity
{
    public const string Name = "velocity";
    public const string DefaultSymbol = "v";
    public const string Dimension = Length.Dimension + " " + Time.Dimension + "-1";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromAcceleration<N>(N acceleration, N time)
        where N : IMultiplyOperators<N, N, N>
        =>
        acceleration * time;

    /// <summary>
    /// Speed reached at a constant acceleration over a distance, <c>sqrt(v0^2 + 2 * a * s)</c>, without the time;
    /// the inverse of <see cref="Distance.FromAcceleration{N}"/>.
    /// </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Equations_of_motion">wikipedia</a>.
    /// A deceleration that stops the body before the distance has no real speed and gives NaN.
    /// </remarks>
    /// <param name="initialVelocity"> Velocity at the start of the distance. </param>
    /// <param name="acceleration"> Constant acceleration along the motion. </param>
    /// <param name="distance"> Distance travelled. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromDistance<N>(N initialVelocity, N acceleration, N distance)
        where N : IRootFunctions<N>
        =>
        N.Sqrt((initialVelocity * initialVelocity) + (N.CreateChecked(2) * acceleration * distance));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromAngularVelocity<N>(N angularVelocity, N radius)
        where N : IMultiplyOperators<N, N, N>
        =>
        angularVelocity * radius;

    /// <summary>
    /// Share of its velocity a body of the given mass keeps after a time under linear drag, the force <c>-b * v</c>:
    /// <c>exp(-b * t / m)</c>, the exact solution of <c>m * dv/dt = -b * v</c>.
    /// </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Drag_(physics)#Very_low_Reynolds_numbers:_Stokes'_drag">wikipedia</a>.
    /// Exact for any time, so a step of any length neither overshoots nor reverses the motion.
    /// </remarks>
    /// <param name="dragCoefficient"> Linear drag coefficient <c>b</c>, force per velocity. </param>
    /// <param name="mass"> Mass of the body. </param>
    /// <param name="time"> Time spent under the drag. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N RetainedUnderLinearDrag<N>(N dragCoefficient, N mass, N time)
        where N : IExponentialFunctions<N>
        =>
        N.Exp(-(dragCoefficient * time / mass));

    /// <summary> Most probable speed of the particles of a gas, the peak of the Maxwell-Boltzmann distribution, <c>sqrt(2 k T / m)</c>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Thermal_velocity">wikipedia</a> </remarks>
    /// <param name="temperature"> Temperature of the gas, zero or above. </param>
    /// <param name="particleMass"> Mass of one particle, above zero. </param>
    /// <param name="boltzmannConstant"> Boltzmann constant, in the real world <see cref="BoltzmannConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N MostProbable<N>(N temperature, N particleMass, N boltzmannConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt((N.One + N.One) * boltzmannConstant * temperature / particleMass);

    /// <summary> Mean speed of the particles of a gas with the Maxwell-Boltzmann distribution, <c>sqrt(8 k T / (pi m))</c>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Maxwell%E2%80%93Boltzmann_distribution">wikipedia</a> </remarks>
    /// <param name="temperature"> Temperature of the gas, zero or above. </param>
    /// <param name="particleMass"> Mass of one particle, above zero. </param>
    /// <param name="boltzmannConstant"> Boltzmann constant, in the real world <see cref="BoltzmannConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N MeanThermal<N>(N temperature, N particleMass, N boltzmannConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(N.CreateTruncating(8) * boltzmannConstant * temperature / (N.Pi * particleMass));

    /// <summary> Root mean square speed of the particles of a gas, <c>sqrt(3 k T / m)</c>, the speed of their mean kinetic energy. </summary>
    /// <remarks>
    /// The mean kinetic energy is <see cref="KineticEnergy.FromTemperature{N}"/>.
    /// <a href="https://en.wikipedia.org/wiki/Maxwell%E2%80%93Boltzmann_distribution">wikipedia</a>
    /// </remarks>
    /// <param name="temperature"> Temperature of the gas, zero or above. </param>
    /// <param name="particleMass"> Mass of one particle, above zero. </param>
    /// <param name="boltzmannConstant"> Boltzmann constant, in the real world <see cref="BoltzmannConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N RootMeanSquare<N>(N temperature, N particleMass, N boltzmannConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(N.CreateTruncating(3) * boltzmannConstant * temperature / particleMass);

    /// <summary> Average velocity over a distance travelled in a time span. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Average<N>(N distance, N time)
        where N : IDivisionOperators<N, N, N>
        =>
        distance / time;

    /// <summary> Velocity of a body of the given mass carrying the given momentum. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMomentum<N>(N momentum, N mass)
        where N : IDivisionOperators<N, N, N>
        =>
        momentum / mass;

    /// <summary> Velocity in a plane of a body of the given mass carrying the given momentum, <c>p / m</c>. </summary>
    /// <remarks> Momentum is conserved, so a body that ejects a momentum recoils with the velocity of its negation. </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N X, N Y) FromMomentum<N>((N X, N Y) momentum, N mass)
        where N : IDivisionOperators<N, N, N>
        =>
        (momentum.X / mass, momentum.Y / mass);

    /// <summary> Velocity in space of a body of the given mass carrying the given momentum, <c>p / m</c>. </summary>
    /// <remarks> Momentum is conserved, so a body that ejects a momentum recoils with the velocity of its negation. </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N X, N Y, N Z) FromMomentum<N>((N X, N Y, N Z) momentum, N mass)
        where N : IDivisionOperators<N, N, N>
        =>
        (momentum.X / mass, momentum.Y / mass, momentum.Z / mass);

    /// <summary> Speed of a body of the given mass carrying the given kinetic energy, <c>sqrt(2 * E / m)</c>. </summary>
    /// <remarks> The inverse of <see cref="KineticEnergy.Linear{N}(N,N)"/>; a negative energy has no real speed and gives NaN. </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromKineticEnergy<N>(N kineticEnergy, N mass)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(N.CreateChecked(2) * kineticEnergy / mass);

    /// <summary>
    /// Terminal velocity of a body falling through a fluid, where the drag of <see cref="DragForce.InFluid{N}"/> balances the weight:
    /// <c>sqrt(2 * m * g / (rho * A * Cd))</c>.
    /// </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Terminal_velocity">wikipedia</a>.
    /// Neglects buoyancy; to include it, pass the mass of the body less the mass of the fluid it displaces.
    /// </remarks>
    /// <param name="mass"> Mass of the body. </param>
    /// <param name="gravity"> Gravitational acceleration. </param>
    /// <param name="fluidDensity"> Density of the fluid. </param>
    /// <param name="area"> Projected area of the body. </param>
    /// <param name="dragCoefficient"> Drag coefficient. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Terminal<N>(N mass, N gravity, N fluidDensity, N area, N dragCoefficient)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(N.CreateChecked(2) * mass * gravity / (fluidDensity * area * dragCoefficient));

    /// <summary> Speed of a fluid flowing out of an opening at the given depth below its surface, <c>sqrt(2 * g * h)</c>. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Torricelli%27s_law">wikipedia</a>.
    /// Torricelli's law, the speed of a free fall from the surface; neglects viscosity and assumes the surface sinks slowly.
    /// </remarks>
    /// <param name="gravity"> Gravitational acceleration. </param>
    /// <param name="depth"> Depth of the opening below the surface. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Torricelli<N>(N gravity, N depth)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(N.CreateChecked(2) * gravity * depth);

    /// <summary>
    /// Change of the normal velocity in an impact, <c>(1 + e) * v_n</c>: the approach is stopped and a share
    /// <paramref name="restitution"/> of it is returned in the opposite direction.
    /// </summary>
    /// <param name="restitution"> Coefficient of restitution. </param>
    /// <param name="normalVelocity"> Normal velocity of approach, of a body against an immovable surface or of two bodies relative to each other. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromRestitution<N>(N restitution, N normalVelocity)
        where N : INumberBase<N>
        =>
        (N.One + restitution) * normalVelocity;

    /// <summary> Velocity of the merged body in a plane, the velocity of the center of mass of the two. </summary>
    /// <remarks>
    /// A body of infinite mass is immovable and the merged body keeps its velocity. Both massless or both infinite
    /// leave the result undefined, NaN for a floating point type.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N X, N Y) Merged<N>((N X, N Y) velocity1, N mass1, (N X, N Y) velocity2, N mass2)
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
    public static (N X, N Y, N Z) Merged<N>((N X, N Y, N Z) velocity1, N mass1, (N X, N Y, N Z) velocity2, N mass2)
        where N : INumberBase<N>
    {
        var (share1, share2) = ReducedMass.Shares(mass1, mass2);
        return (
            (velocity1.X * share2) + (velocity2.X * share1),
            (velocity1.Y * share2) + (velocity2.Y * share1),
            (velocity1.Z * share2) + (velocity2.Z * share1));
    }
}
