using SPhysics.Mechanics;
using SMath.Functions1;
using System.Runtime.CompilerServices;
using System.Numerics;
namespace SPhysics.Thermodynamics;

/// <summary>Thermodynamic temperature quantity.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Temperature">wikipedia</a></remarks>
public static class Temperature
{
    public const string Name = "thermodynamic temperature";
    public const string DefaultSymbol = "T";
    public const string Dimension = "Θ";

    /// <summary> Change of the temperature of a body that takes in <paramref name="heat"/>, <c>dT = Q / (m * c)</c>. </summary>
    /// <param name="heat"> Heat taken in, negative when given off. </param>
    /// <param name="mass"> Mass of the body. </param>
    /// <param name="specificHeatCapacity"> Specific heat capacity of its material. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromHeat<N>(N heat, N mass, N specificHeatCapacity)
        where N : IMultiplyOperators<N, N, N>, IDivisionOperators<N, N, N>
        =>
        heat / (mass * specificHeatCapacity);

    /// <summary>Temperature of a surface that radiates the given power, the inverse of <see cref="Power.FromTemperature{N}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromPower<N>(N power, N area, N emissivity, N stefanBoltzmannConstant)
        where N : IRootFunctions<N>
        =>
        Root4.Eval(power / (emissivity * stefanBoltzmannConstant * area));

    /// <summary>
    /// Surface temperature under a grey atmosphere in radiative equilibrium, in the Eddington approximation,
    /// <c>T_s = T_e (1 + 3 tau / 4)^(1/4)</c>.
    /// </summary>
    /// <remarks>
    /// The atmosphere absorbs the thermal radiation of every wavelength alike and lets the sunlight through, so the surface
    /// warms until the top of the atmosphere radiates with the effective temperature.
    /// <a href="https://en.wikipedia.org/wiki/Idealized_greenhouse_model">idealized greenhouse model</a>,
    /// <a href="https://en.wikipedia.org/wiki/Temperature">wikipedia</a>
    /// </remarks>
    /// <param name="effectiveTemperature"> Effective temperature, the one the body radiates to space with, zero or above. </param>
    /// <param name="opticalDepth"> Optical depth of the atmosphere for thermal radiation, zero or above. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N GreyAtmosphere<N>(N effectiveTemperature, N opticalDepth)
        where N : IRootFunctions<N>
        =>
        effectiveTemperature * Root4.Eval(N.One + (N.CreateTruncating(3) * opticalDepth / N.CreateTruncating(4)));
}
