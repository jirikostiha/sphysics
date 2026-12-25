using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Mechanics;

namespace SPhysics.Fluids;

/// <summary> Speed of sound, the speed of a small pressure wave through a medium. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Speed_of_sound">wikipedia</a> </remarks>
public static class SpeedOfSound
{
    public const string Name = "speed of sound";
    public const string DefaultSymbol = "c";
    public const string Dimension = Velocity.Dimension;

    /// <summary> Speed of sound in an ideal gas, <c>sqrt(gamma k T / m)</c>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Speed_of_sound">wikipedia</a> </remarks>
    /// <param name="temperature"> Temperature of the gas, zero or above. </param>
    /// <param name="particleMass"> Mass of one particle, above zero. </param>
    /// <param name="heatCapacityRatio"> Heat capacity ratio of the gas, 5/3 for one atom in a molecule, about 7/5 for two. </param>
    /// <param name="boltzmannConstant"> Boltzmann constant, in the real world <see cref="BoltzmannConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N IdealGas<N>(N temperature, N particleMass, N heatCapacityRatio, N boltzmannConstant)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(heatCapacityRatio * boltzmannConstant * temperature / particleMass);
}
