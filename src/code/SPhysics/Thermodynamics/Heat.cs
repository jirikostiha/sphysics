using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Mechanics;

namespace SPhysics.Thermodynamics;

/// <summary> Heat a body takes in or gives off as its temperature changes, through its specific heat capacity. </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Specific_heat_capacity">wikipedia</a></remarks>
public static class Heat
{
    public const string Name = "heat";
    public const string DefaultSymbol = "Q";
    public const string Dimension = Energy.Dimension;

    /// <summary> Heat that changes the temperature of a body by <paramref name="temperatureChange"/>, <c>Q = m * c * dT</c>. </summary>
    /// <param name="mass"> Mass of the body. </param>
    /// <param name="specificHeatCapacity"> Specific heat capacity of its material. </param>
    /// <param name="temperatureChange"> Change of its temperature. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromTemperatureChange<N>(N mass, N specificHeatCapacity, N temperatureChange)
        where N : IMultiplyOperators<N, N, N>
        =>
        mass * specificHeatCapacity * temperatureChange;

    /// <summary> Heat a body takes in or gives off as it changes its phase at a constant temperature, <c>Q = m * L</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Latent_heat">wikipedia</a></remarks>
    /// <param name="mass"> Mass of the body that changes its phase. </param>
    /// <param name="specificLatentHeat"> Specific latent heat of the phase change, of fusion or of vaporisation. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Latent<N>(N mass, N specificLatentHeat)
        where N : IMultiplyOperators<N, N, N>
        =>
        mass * specificLatentHeat;
}
