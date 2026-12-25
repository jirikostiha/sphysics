using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Thermodynamics;

/// <summary> Melting point: the temperature at which a solid and its liquid are in equilibrium. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Melting_point">wikipedia</a> </remarks>
public static class MeltingPoint
{
    public const string Name = "melting point";
    public const string DefaultSymbol = "T_m";
    public const string Dimension = Temperature.Dimension;

    /// <summary> Melting point at a pressure, from a known one, by the Simon-Glatzel equation, <c>T_0 (1 + (p - p_0) / a)^(1 / c)</c>. </summary>
    /// <remarks>
    /// An empirical law with two constants measured for each material; it holds for solids whose melting point rises with the
    /// pressure, so not for common ice.
    /// <a href="https://en.wikipedia.org/wiki/Simon%E2%80%93Glatzel_equation">Simon-Glatzel equation</a>,
    /// <a href="https://en.wikipedia.org/wiki/Melting_point">wikipedia</a>
    /// </remarks>
    /// <param name="pressure"> Pressure on the solid, from the reference one up. </param>
    /// <param name="referencePressure"> Pressure of the known melting point, usually of the triple point. </param>
    /// <param name="referenceTemperature"> Known melting point at the reference pressure, above zero. </param>
    /// <param name="pressureConstant"> Constant <c>a</c> of the material, a pressure above zero. </param>
    /// <param name="exponent"> Constant <c>c</c> of the material, without a unit, above zero. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N SimonGlatzel<N>(N pressure, N referencePressure, N referenceTemperature, N pressureConstant, N exponent)
        where N : IPowerFunctions<N>
        =>
        referenceTemperature * N.Pow(N.One + ((pressure - referencePressure) / pressureConstant), N.One / exponent);
}
