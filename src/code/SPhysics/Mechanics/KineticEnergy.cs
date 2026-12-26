using System.Numerics;
using System.Runtime.CompilerServices;

using SMath.Geometry2D;
using SMath.Geometry3D;

namespace SPhysics.Mechanics;

/// <summary>Kinetic energy</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Kinetic_energy">wikipedia</a></remarks>
public static class KineticEnergy
{
    /// <summary>Kinetic energy of linear motion.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Linear<N>(N mass, N velocity)
        where N : INumberBase<N>
        =>
        mass * (velocity * velocity) / N.CreateTruncating(2);

    /// <summary> Kinetic energy of a body moving at a velocity in a plane, <c>m * |v|^2 / 2</c>, without a square root. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Linear<N>(N mass, (N X, N Y) velocity)
        where N : INumberBase<N>
        =>
        mass * GeometricVector2.DotProduct.FromCartesian(velocity, velocity) / N.CreateTruncating(2);

    /// <summary> Kinetic energy of a body moving at a velocity in space, <c>m * |v|^2 / 2</c>, without a square root. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Linear<N>(N mass, (N X, N Y, N Z) velocity)
        where N : INumberBase<N>
        =>
        mass * GeometricVector3.DotProduct.FromCartesian(velocity, velocity) / N.CreateTruncating(2);

    /// <summary> Mean kinetic energy of the linear motion of a gas particle, <c>3/2 k T</c>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Kinetic_theory_of_gases">wikipedia</a> </remarks>
    /// <param name="temperature"> Temperature of the gas, zero or above. </param>
    /// <param name="boltzmannConstant"> Boltzmann constant, in the real world <see cref="BoltzmannConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromTemperature<N>(N temperature, N boltzmannConstant)
        where N : INumberBase<N>
        =>
        N.CreateTruncating(3) * boltzmannConstant * temperature / N.CreateTruncating(2);

    /// <summary>Kinetic energy of spinning motion.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Spinning<N>(N momentOfInertia, N angularVelocity)
        where N : INumberBase<N>
        =>
        momentOfInertia * (angularVelocity * angularVelocity) / N.CreateTruncating(2);

    /// <summary> Kinetic energy of a rigid body in space spinning at an angular velocity, <c>omega^T * I * omega / 2</c>. </summary>
    /// <param name="inertiaTensor"> Inertia tensor of the body, in the frame of the angular velocity. </param>
    /// <param name="angularVelocity"> Angular velocity of the body. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Spinning<N>((N XX, N YY, N ZZ, N XY, N XZ, N YZ) inertiaTensor, (N X, N Y, N Z) angularVelocity)
        where N : INumberBase<N>
        =>
        GeometricVector3.DotProduct.FromCartesian(angularVelocity, InertiaTensor.Apply(inertiaTensor, angularVelocity)) / N.CreateTruncating(2);

    /// <summary>
    /// Kinetic energy of a body rolling without slipping, <c>m * v^2 / 2 + I * (v / r)^2 / 2</c>: the sum of
    /// <see cref="Linear{N}(N,N)"/> and <see cref="Spinning{N}(N,N)"/> at the angular velocity <c>v / r</c>.
    /// </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Rolling">wikipedia</a></remarks>
    /// <param name="mass"> Mass of the body. </param>
    /// <param name="velocity"> Velocity of the centre of the body. </param>
    /// <param name="momentOfInertia"> Moment of inertia of the body about its axis of rolling. </param>
    /// <param name="radius"> Rolling radius of the body. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Rolling<N>(N mass, N velocity, N momentOfInertia, N radius)
        where N : INumberBase<N>
        =>
        Linear(mass, velocity) + Spinning(momentOfInertia, velocity / radius);

    /// <summary>Kinetic energy of linear motion from momentum.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMomentum<N>(N momentum, N mass)
        where N : INumberBase<N>
    {
        if (NarrowFloat.Is<N>())
            return N.CreateTruncating(FromMomentum(double.CreateTruncating(momentum), double.CreateTruncating(mass)));

        return (momentum * momentum) / (N.CreateTruncating(2) * mass);
    }

    /// <summary> Total kinetic energy of linear motion of bodies in a plane, <c>sum(m * |v|^2 / 2)</c>. </summary>
    /// <param name="velocities"> Velocities of the bodies. </param>
    /// <param name="masses"> Masses of the bodies, as many as there are velocities. </param>
    public static N Total<N>(ReadOnlySpan<(N X, N Y)> velocities, ReadOnlySpan<N> masses)
        where N : INumberBase<N>
    {
        SystemSpans.RequireLengths(velocities.Length, masses.Length);

        N total = N.Zero;
        for (int i = 0; i < velocities.Length; i++)
        {
            total += Linear(masses[i], velocities[i]);
        }

        return total;
    }

    /// <summary> Total kinetic energy of linear motion of bodies in space, <c>sum(m * |v|^2 / 2)</c>. </summary>
    /// <param name="velocities"> Velocities of the bodies. </param>
    /// <param name="masses"> Masses of the bodies, as many as there are velocities. </param>
    public static N Total<N>(ReadOnlySpan<(N X, N Y, N Z)> velocities, ReadOnlySpan<N> masses)
        where N : INumberBase<N>
    {
        SystemSpans.RequireLengths(velocities.Length, masses.Length);

        N total = N.Zero;
        for (int i = 0; i < velocities.Length; i++)
        {
            total += Linear(masses[i], velocities[i]);
        }

        return total;
    }

    /// <summary>
    /// Kinetic energy the merging turns into heat in a plane, <c>mu * |v1 - v2|^2 / 2</c>: all of the energy of the
    /// motion of the two relative to their center of mass.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Lost<N>((N X, N Y) velocity1, N mass1, (N X, N Y) velocity2, N mass2)
        where N : INumberBase<N>
        =>
        KineticEnergy.Linear(ReducedMass.FromMasses(mass1, mass2), GeometricVector2.Direction.FromCartesian(velocity2, velocity1));

    /// <summary>
    /// Kinetic energy the merging turns into heat in space, <c>mu * |v1 - v2|^2 / 2</c>: all of the energy of the
    /// motion of the two relative to their center of mass.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Lost<N>((N X, N Y, N Z) velocity1, N mass1, (N X, N Y, N Z) velocity2, N mass2)
        where N : INumberBase<N>
        =>
        KineticEnergy.Linear(ReducedMass.FromMasses(mass1, mass2), GeometricVector3.Direction.FromCartesian(velocity2, velocity1));
}
