using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Radiation;

/// <summary> Transmittance: the share of the radiation that passes through a medium. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Transmittance">wikipedia</a> </remarks>
public static class Transmittance
{
    public const string Name = "transmittance";
    public const string DefaultSymbol = "T";
    public const string Dimension = "1";

    /// <summary> Transmittance of a medium by the Beer-Lambert law, <c>e^(-tau)</c>. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Beer%E2%80%93Lambert_law">Beer-Lambert law</a>,
    /// <a href="https://en.wikipedia.org/wiki/Transmittance">wikipedia</a>
    /// </remarks>
    /// <param name="opticalDepth"> Optical depth of the medium along the path, zero or above. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromOpticalDepth<N>(N opticalDepth)
        where N : IExponentialFunctions<N>
        =>
        N.Exp(-opticalDepth);
}
