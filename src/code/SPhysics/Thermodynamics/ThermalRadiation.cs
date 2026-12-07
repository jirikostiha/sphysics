using System.Numerics;
using System.Runtime.CompilerServices;

using SMath.Functions1;
using SMath.Geometry3D;

namespace SPhysics.Thermodynamics;

/// <summary>Thermal radiation of a grey body, the Stefan-Boltzmann law.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Stefan%E2%80%93Boltzmann_law">wikipedia</a></remarks>
public static class ThermalRadiation
{
    /// <summary> Stefan-Boltzmann constant in real world, W m^-2 K^-4. </summary>
    public const double StefanBoltzmannConstant = 5.670374419e-8;

    /// <summary>Power radiated by a surface, P = emissivity * sigma * A * T^4.</summary>
    /// <param name="area"> Radiating surface area. </param>
    /// <param name="temperature"> Absolute temperature of the surface. </param>
    /// <param name="emissivity"> Emissivity, 1 for a black body. </param>
    /// <param name="stefanBoltzmannConstant"> Stefan-Boltzmann constant, <see cref="StefanBoltzmannConstant"/> in real world. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Power<N>(N area, N temperature, N emissivity, N stefanBoltzmannConstant)
        where N : INumberBase<N>
    {
        N squared = temperature * temperature;
        return emissivity * stefanBoltzmannConstant * area * (squared * squared);
    }

    /// <summary>Temperature of a surface that radiates the given power, the inverse of <see cref="Power{N}"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N TemperatureFromPower<N>(N power, N area, N emissivity, N stefanBoltzmannConstant)
        where N : IRootFunctions<N>
        =>
        Root4.Eval(power / (emissivity * stefanBoltzmannConstant * area));

    /// <summary>Irradiance (flux density) at a distance from an isotropic source, E = P / (4 pi d^2).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Irradiance<N>(N power, N distance)
        where N : IFloatingPointConstants<N>
        =>
        power / Sphere.Surface.Area.FromRadius(distance);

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
