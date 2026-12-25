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

    /// <summary> Optical depth of a uniform medium along a path, <c>kappa rho s</c>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Optical_depth">wikipedia</a> </remarks>
    /// <param name="opacity"> Opacity of the medium, its absorption cross section per mass, zero or above. </param>
    /// <param name="density"> Density of the medium, zero or above. </param>
    /// <param name="pathLength"> Length of the path through it, zero or above. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromOpacity<N>(N opacity, N density, N pathLength)
        where N : IMultiplyOperators<N, N, N>
        =>
        opacity * density * pathLength;

    /// <summary> Optical depth of a medium that lets a share of the radiation through, <c>-ln T</c>; the inverse of <see cref="Transmittance.FromOpticalDepth{N}"/>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Optical_depth">wikipedia</a> </remarks>
    /// <param name="transmittance"> Share of the radiation that passes through, above zero, at most one. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromTransmittance<N>(N transmittance)
        where N : ILogarithmicFunctions<N>
        =>
        -N.Log(transmittance);
}
