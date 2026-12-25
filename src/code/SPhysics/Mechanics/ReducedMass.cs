using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>
/// Reduced mass, <c>m1 * m2 / (m1 + m2)</c>.
/// The inertia of the relative motion of two bodies: the two-body problem reduces to one body of
/// this mass, and the kinetic energy of the relative motion is <c>1/2 * mu * v^2</c>.
/// </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Reduced_mass">wikipedia</a>.
/// Gives the limits of the formula: a massless body makes it 0, also when both are massless since it never exceeds the
/// lighter mass; an infinite, immovable body makes it the mass of the other one.
/// </remarks>
public static class ReducedMass
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMasses<N>(N mass1, N mass2)
        where N : INumberBase<N>
    {
        if (N.IsPositiveInfinity(mass1))
            return mass2;
        if (N.IsPositiveInfinity(mass2))
            return mass1;
        if (N.IsZero(mass1) || N.IsZero(mass2))
            return N.Zero;

        if (NarrowFloat.Is<N>())
            return N.CreateTruncating(FromMasses(double.CreateTruncating(mass1), double.CreateTruncating(mass2)));

        return mass1 * mass2 / (mass1 + mass2);
    }

    /// <summary>
    /// Shares of a change of the relative velocity of two bodies that each of them takes, <c>mu / m1 = m2 / (m1 + m2)</c>
    /// and <c>mu / m2 = m1 / (m1 + m2)</c>: the two add up to 1 and the lighter body takes more.
    /// </summary>
    /// <remarks>
    /// Gives the limits: an infinite, immovable body takes none and the other one all, a massless body all and the other
    /// one none. Both massless or both infinite leave the shares undefined, NaN for a floating point type.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static (N First, N Second) Shares<N>(N mass1, N mass2)
        where N : INumberBase<N>
    {
        bool infinite1 = N.IsPositiveInfinity(mass1);
        if (infinite1 != N.IsPositiveInfinity(mass2))
            return infinite1 ? (N.Zero, N.One) : (N.One, N.Zero);

        N total = mass1 + mass2;
        return (mass2 / total, mass1 / total);
    }
}
