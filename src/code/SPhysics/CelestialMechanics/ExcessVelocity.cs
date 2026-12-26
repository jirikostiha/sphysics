using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.CelestialMechanics;

/// <summary> Hyperbolic excess velocity, the speed a body keeps far away from the central body on a hyperbolic orbit. </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Hyperbolic_trajectory#Semi-major_axis,_energy_and_hyperbolic_excess_velocity">wikipedia</a></remarks>
public static class ExcessVelocity
{
    /// <summary> From the semi-major axis, <c>sqrt(-G * M / a)</c>. </summary>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit, negative on a hyperbolic one. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromSemiMajorAxis<N>(N mass, N semiMajorAxis, N gravitationalConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(CharacteristicEnergy.FromSemiMajorAxis(mass, semiMajorAxis, gravitationalConstant));

    /// <summary> From the specific orbital energy, <c>sqrt(2 * epsilon)</c>, all of it kinetic far away. </summary>
    /// <param name="specificOrbitalEnergy"> Specific orbital energy, positive on a hyperbolic orbit, see <see cref="SpecificOrbitalEnergy"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromSpecificOrbitalEnergy<N>(N specificOrbitalEnergy)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(CharacteristicEnergy.FromSpecificOrbitalEnergy(specificOrbitalEnergy));
}
