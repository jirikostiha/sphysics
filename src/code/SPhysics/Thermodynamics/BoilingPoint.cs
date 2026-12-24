using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Thermodynamics;

/// <summary> Boiling point: the temperature at which the vapour pressure of a liquid equals the pressure around it. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Boiling_point">wikipedia</a> </remarks>
public static class BoilingPoint
{
    public const string Name = "boiling point";
    public const string DefaultSymbol = "T_b";
    public const string Dimension = Temperature.Dimension;

    /// <summary>
    /// Boiling point at a pressure, from a known one, by the Clausius-Clapeyron relation with a constant heat of vaporization,
    /// <c>1 / T = 1 / T_0 - R ln(p / p_0) / L</c>.
    /// </summary>
    /// <remarks>
    /// The vapour is an ideal gas and the volume of the liquid is neglected; the heat of vaporization falls towards the critical
    /// point, where the relation no longer holds.
    /// <a href="https://en.wikipedia.org/wiki/Clausius%E2%80%93Clapeyron_relation">Clausius-Clapeyron relation</a>,
    /// <a href="https://en.wikipedia.org/wiki/Boiling_point">wikipedia</a>
    /// </remarks>
    /// <param name="pressure"> Pressure around the liquid, above zero. </param>
    /// <param name="referencePressure"> Pressure of the known boiling point, above zero. </param>
    /// <param name="referenceTemperature"> Known boiling point at the reference pressure, above zero. </param>
    /// <param name="molarHeatOfVaporization"> Heat that vaporizes one mole of the liquid, above zero. </param>
    /// <param name="molarGasConstant"> Molar gas constant, in the real world <see cref="MolarGasConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N ClausiusClapeyron<N>(N pressure, N referencePressure, N referenceTemperature, N molarHeatOfVaporization, N molarGasConstant)
        where N : ILogarithmicFunctions<N>, IDivisionOperators<N, N, N>, ISubtractionOperators<N, N, N>, IMultiplyOperators<N, N, N>
        =>
        N.One / ((N.One / referenceTemperature) - (molarGasConstant * N.Log(pressure / referencePressure) / molarHeatOfVaporization));
}
