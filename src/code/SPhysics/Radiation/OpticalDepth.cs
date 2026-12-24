using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Functions1;

namespace SPhysics.Radiation;

/// <summary> Optical depth: the natural logarithm of the factor by which a medium weakens the radiation passing through it. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Optical_depth">wikipedia</a> </remarks>
public static class OpticalDepth
{
    public const string Name = "optical depth";
    public const string DefaultSymbol = "τ";
    public const string Dimension = "1";

    /// <summary>
    /// Optical depth of a grey atmosphere in radiative equilibrium that lifts the surface to <paramref name="surfaceTemperature"/>
    /// over the <paramref name="effectiveTemperature"/>, <c>4/3 ((T_s / T_e)^4 - 1)</c>; the inverse of <see cref="Thermodynamics.Temperature.GreyAtmosphere{N}"/>.
    /// </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Optical_depth">wikipedia</a> </remarks>
    /// <param name="surfaceTemperature"> Temperature of the surface, zero or above. </param>
    /// <param name="effectiveTemperature"> Effective temperature, the one the body radiates to space with, above zero. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N GreyAtmosphere<N>(N surfaceTemperature, N effectiveTemperature)
        where N : INumberBase<N>
        =>
        N.CreateTruncating(4) / N.CreateTruncating(3) * (Power4.Eval(surfaceTemperature / effectiveTemperature) - N.One);
}
