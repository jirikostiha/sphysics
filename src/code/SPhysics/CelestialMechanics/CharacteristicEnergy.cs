using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.CelestialMechanics;

/// <summary> Characteristic energy C3, twice the specific orbital energy, the square of the hyperbolic excess velocity. </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Characteristic_energy">wikipedia</a>
/// Negative on an elliptic orbit, zero on a parabolic one and positive on a hyperbolic one.
/// </remarks>
public static class CharacteristicEnergy
{
    /// <summary> From the semi-major axis, <c>-G * M / a</c>. </summary>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit, negative on a hyperbolic one. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromSemiMajorAxis<N>(N mass, N semiMajorAxis, N gravitationalConstant)
        where N : INumberBase<N>
        =>
        -gravitationalConstant * mass / semiMajorAxis;

    /// <summary> From the hyperbolic excess velocity, <c>v^2</c>. </summary>
    /// <param name="excessVelocity"> Hyperbolic excess velocity, see <see cref="ExcessVelocity"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromExcessVelocity<N>(N excessVelocity)
        where N : INumberBase<N>
        =>
        excessVelocity * excessVelocity;

    /// <summary> From the specific orbital energy, <c>2 * epsilon</c>. </summary>
    /// <param name="specificOrbitalEnergy"> Specific orbital energy, see <see cref="SpecificOrbitalEnergy"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromSpecificOrbitalEnergy<N>(N specificOrbitalEnergy)
        where N : INumberBase<N>
        =>
        N.CreateTruncating(2) * specificOrbitalEnergy;
}
