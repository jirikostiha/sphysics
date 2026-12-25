using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Mechanics;

namespace SPhysics.Thermodynamics;

/// <summary> Lapse rate, the fall of the temperature of an atmosphere with height. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Lapse_rate">wikipedia</a> </remarks>
public static class LapseRate
{
    public const string Name = "lapse rate";
    public const string DefaultSymbol = "Γ";
    public const string Dimension = Temperature.Dimension + " " + Length.Dimension + "-1";

    /// <summary> Dry adiabatic lapse rate, <c>g / c_p</c>: the cooling of a rising parcel of gas that exchanges no heat. </summary>
    /// <remarks>
    /// An atmosphere that cools faster with height is unstable and starts to convect.
    /// <a href="https://en.wikipedia.org/wiki/Lapse_rate">wikipedia</a>
    /// </remarks>
    /// <param name="gravity"> Gravitational acceleration, zero or above. </param>
    /// <param name="specificHeatCapacity"> Specific heat capacity of the gas at a constant pressure, above zero. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N DryAdiabatic<N>(N gravity, N specificHeatCapacity)
        where N : IDivisionOperators<N, N, N>
        =>
        gravity / specificHeatCapacity;
}
