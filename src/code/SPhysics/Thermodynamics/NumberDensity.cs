using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Mechanics;

namespace SPhysics.Thermodynamics;

/// <summary> Number density, the number of particles per volume. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Number_density">wikipedia</a> </remarks>
public static class NumberDensity
{
    public const string Name = "number density";
    public const string DefaultSymbol = "n";
    public const string Dimension = Length.Dimension + "-3";

    /// <summary> Number density of an ideal gas, <c>p / (k T)</c>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Number_density">wikipedia</a> </remarks>
    /// <param name="pressure"> Pressure of the gas, zero or above. </param>
    /// <param name="temperature"> Temperature of the gas, above zero. </param>
    /// <param name="boltzmannConstant"> Boltzmann constant, in the real world <see cref="BoltzmannConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N IdealGas<N>(N pressure, N temperature, N boltzmannConstant)
        where N : IMultiplyOperators<N, N, N>, IDivisionOperators<N, N, N>
        =>
        pressure / (boltzmannConstant * temperature);
}
