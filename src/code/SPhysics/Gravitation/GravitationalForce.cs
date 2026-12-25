using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Gravitation;

/// <summary>Attraction force</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Gravity">wikipedia</a></remarks>
public static class GravitationalForce
{
    /// <summary>
    /// Gravitational force between two bodies outside each other, <c>-G * m1 * m2 / r^2</c>, Newton's law of universal
    /// gravitation; negative as the force attracts, the sign of a radial force like <see cref="GravitationalIntensity"/>.
    /// </summary>
    /// <typeparam name="N"> Number type </typeparam>
    /// <param name="mass1"> Mass of point 1 </param>
    /// <param name="mass2"> Mass of point 2 </param>
    /// <param name="distance"> Distance of points. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMasses<N>(N mass1, N mass2, N distance)
        where N : INumberBase<N>
        =>
        FromMasses(mass1, mass2, distance, N.CreateTruncating(GravitationalConstant.Value));

    /// <summary>
    /// Gravitational force between two bodies outside each other, <c>-G * m1 * m2 / r^2</c>, Newton's law of universal
    /// gravitation; negative as the force attracts, the sign of a radial force like <see cref="GravitationalIntensity"/>.
    /// </summary>
    /// <typeparam name="N"> Number type </typeparam>
    /// <param name="mass1"> Mass of point 1 </param>
    /// <param name="mass2"> Mass of point 2 </param>
    /// <param name="distance"> Distance of points. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMasses<N>(N mass1, N mass2, N distance, N gravitationalConstant)
        where N : INumberBase<N>
    {
        if (NarrowFloat.Is<N>())
            return N.CreateTruncating(FromMasses(double.CreateTruncating(mass1), double.CreateTruncating(mass2), double.CreateTruncating(distance), double.CreateTruncating(gravitationalConstant)));

        return -gravitationalConstant * mass1 * mass2 / (distance * distance);
    }

    /// <summary> Gravitational force on the body at <paramref name="index"/> from all the other bodies in a plane. </summary>
    /// <param name="positions"> Positions of the bodies. </param>
    /// <param name="masses"> Masses of the bodies, as many as there are positions. </param>
    /// <param name="index"> Index of the body the force acts on. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    /// <remarks> A body at the same place as the target, the target itself included, exerts no force. </remarks>
    public static (N Fx, N Fy) FromBodies<N>(ReadOnlySpan<(N X, N Y)> positions, ReadOnlySpan<N> masses, int index, N gravitationalConstant)
        where N : IRootFunctions<N>
    {
        SystemSpans.RequireLengths(positions.Length, masses.Length);

        return FromBodies(positions[index], masses[index], positions, masses, gravitationalConstant);
    }

    /// <summary> Gravitational force on a target body from the bodies in a plane. </summary>
    /// <param name="target"> Position of the body the force acts on. </param>
    /// <param name="targetMass"> Mass of the body the force acts on. </param>
    /// <param name="positions"> Positions of the attracting bodies. </param>
    /// <param name="masses"> Masses of the attracting bodies, as many as there are positions. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    /// <remarks> A body at the same place as the target exerts no force, which leaves the target itself out if it is among them. </remarks>
    public static (N Fx, N Fy) FromBodies<N>((N X, N Y) target, N targetMass, ReadOnlySpan<(N X, N Y)> positions, ReadOnlySpan<N> masses, N gravitationalConstant)
        where N : IRootFunctions<N>
    {
        SystemSpans.RequireLengths(positions.Length, masses.Length);

        N Fx = N.Zero, Fy = N.Zero;
        N GmTarget = gravitationalConstant * targetMass;

        for (int i = 0; i < positions.Length; i++)
        {
            N dx = positions[i].X - target.X;
            N dy = positions[i].Y - target.Y;
            N r2 = dx * dx + dy * dy;

            if (r2 == N.Zero) continue; // Avoid division by zero (the target itself, or a body at its place)

            N invR = N.One / N.Sqrt(r2);
            N F_over_r = (GmTarget * invR) * (masses[i] * invR) * invR; // Force magnitude divided by the distance, so multiplying by dx/dy gives the components; the product of the masses alone would leave float

            Fx += F_over_r * dx;
            Fy += F_over_r * dy;
        }

        return (Fx, Fy);
    }
}
