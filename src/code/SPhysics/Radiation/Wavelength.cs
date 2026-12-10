using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Radiation;

/// <summary>Wavelength of radiation.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Wavelength">wikipedia</a></remarks>
public static class Wavelength
{
    /// <summary> Wavelength at which a black body of the given temperature radiates the most, Wien's law <c>b / T</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Wien%27s_displacement_law">wikipedia</a></remarks>
    /// <param name="temperature"> Absolute temperature of the body. </param>
    /// <param name="wienConstant"> Wien's displacement constant, <see cref="WienConstant.Value"/> in real world. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromTemperature<N>(N temperature, N wienConstant)
        where N : IDivisionOperators<N, N, N>
        =>
        wienConstant / temperature;
}
