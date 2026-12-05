using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics;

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
    public static N Eval<N>(N mass1, N mass2)
        where N : INumberBase<N>
    {
        if (N.IsPositiveInfinity(mass1))
            return mass2;
        if (N.IsPositiveInfinity(mass2))
            return mass1;
        if (N.IsZero(mass1) || N.IsZero(mass2))
            return N.Zero;

        return mass1 * mass2 / (mass1 + mass2);
    }
}
