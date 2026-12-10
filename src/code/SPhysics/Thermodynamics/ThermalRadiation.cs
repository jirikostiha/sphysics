using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Thermodynamics;

/// <summary>Thermal radiation of a grey body, the Stefan-Boltzmann law.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Stefan%E2%80%93Boltzmann_law">wikipedia</a></remarks>
public static class ThermalRadiation
{
    /// <summary> Stefan-Boltzmann constant in real world, W m^-2 K^-4. </summary>
    public const double StefanBoltzmannConstant = 5.670374419e-8;

    /// <summary> Wavelength at which a black body of the given temperature radiates the most, Wien's law <c>b / T</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Wien%27s_displacement_law">wikipedia</a></remarks>
    /// <param name="temperature"> Absolute temperature of the body. </param>
    /// <param name="wienConstant"> Wien's displacement constant, <see cref="WienConstant.Value"/> in real world. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N PeakWavelength<N>(N temperature, N wienConstant)
        where N : IDivisionOperators<N, N, N>
        =>
        wienConstant / temperature;
}
