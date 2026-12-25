using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Thermodynamics;

namespace SPhysics.Mechanics;

/// <summary>Volumetric mass density or specific mass.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Density">wikipedia</a></remarks>
public static class Density
{
    public const string Name = "density";
    public const string DefaultSymbol = "ρ";
    public const string Dimension = Mass.Dimension + " " + Length.Dimension + "-3";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Average<N>(N volume, N mass)
        where N : IDivisionOperators<N, N, N>
        =>
        mass / volume;

    /// <summary> Density of an ideal gas, <c>p m / (k T)</c>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Ideal_gas_law">wikipedia</a> </remarks>
    /// <param name="pressure"> Pressure of the gas, zero or above. </param>
    /// <param name="temperature"> Temperature of the gas, above zero. </param>
    /// <param name="particleMass"> Mass of one particle, zero or above. </param>
    /// <param name="boltzmannConstant"> Boltzmann constant, in the real world <see cref="BoltzmannConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N IdealGas<N>(N pressure, N temperature, N particleMass, N boltzmannConstant)
        where N : IMultiplyOperators<N, N, N>, IDivisionOperators<N, N, N>
        =>
        particleMass * NumberDensity.IdealGas(pressure, temperature, boltzmannConstant);
}
