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
}
