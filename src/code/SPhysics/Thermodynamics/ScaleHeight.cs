using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Mechanics;

namespace SPhysics.Thermodynamics;

/// <summary> Scale height, the height over which the pressure of an atmosphere of one temperature falls by the factor e. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Scale_height">wikipedia</a> </remarks>
public static class ScaleHeight
{
    public const string Name = "scale height";
    public const string DefaultSymbol = "H";
    public const string Dimension = Length.Dimension;

    /// <summary> Scale height of an atmosphere of an ideal gas, <c>k T / (m g)</c>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Scale_height">wikipedia</a> </remarks>
    /// <param name="temperature"> Temperature of the atmosphere, zero or above. </param>
    /// <param name="particleMass"> Mass of one particle, above zero. </param>
    /// <param name="gravity"> Gravitational acceleration, above zero. </param>
    /// <param name="boltzmannConstant"> Boltzmann constant, in the real world <see cref="BoltzmannConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromTemperature<N>(N temperature, N particleMass, N gravity, N boltzmannConstant)
        where N : IMultiplyOperators<N, N, N>, IDivisionOperators<N, N, N>
        =>
        boltzmannConstant * temperature / (particleMass * gravity);
}
