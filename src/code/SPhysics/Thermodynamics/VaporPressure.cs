using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Fluids;

namespace SPhysics.Thermodynamics;

/// <summary> Vapor pressure: the pressure of a vapor in equilibrium with its liquid or solid. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Vapor_pressure">wikipedia</a> </remarks>
public static class VaporPressure
{
    public const string Name = "vapor pressure";
    public const string DefaultSymbol = "p_v";
    public const string Dimension = Pressure.Dimension;

    /// <summary>
    /// Vapor pressure at a temperature, from a known one, by the Clausius-Clapeyron relation with a constant heat of vaporization,
    /// <c>p = p_0 e^(L / R (1 / T_0 - 1 / T))</c>; the inverse of <see cref="BoilingPoint.ClausiusClapeyron{N}"/>.
    /// </summary>
    /// <remarks>
    /// With the heat of sublimation it gives the pressure over a solid, such as ice.
    /// <a href="https://en.wikipedia.org/wiki/Clausius%E2%80%93Clapeyron_relation">Clausius-Clapeyron relation</a>,
    /// <a href="https://en.wikipedia.org/wiki/Vapor_pressure">wikipedia</a>
    /// </remarks>
    /// <param name="temperature"> Temperature of the liquid, above zero. </param>
    /// <param name="referencePressure"> Known vapor pressure at the reference temperature, zero or above. </param>
    /// <param name="referenceTemperature"> Temperature of the known vapor pressure, above zero. </param>
    /// <param name="molarHeatOfVaporization"> Heat that vaporizes one mole of the liquid, zero or above. </param>
    /// <param name="molarGasConstant"> Molar gas constant, in the real world <see cref="MolarGasConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N ClausiusClapeyron<N>(N temperature, N referencePressure, N referenceTemperature, N molarHeatOfVaporization, N molarGasConstant)
        where N : IExponentialFunctions<N>
        =>
        referencePressure * N.Exp(molarHeatOfVaporization / molarGasConstant * ((N.One / referenceTemperature) - (N.One / temperature)));
}
