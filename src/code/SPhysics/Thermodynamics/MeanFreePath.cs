using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Mechanics;

namespace SPhysics.Thermodynamics;

/// <summary> Mean free path, the average distance a particle of a gas travels between two collisions. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Mean_free_path">wikipedia</a> </remarks>
public static class MeanFreePath
{
    public const string Name = "mean free path";
    public const string DefaultSymbol = "ℓ";
    public const string Dimension = Length.Dimension;

    /// <summary> Mean free path in a gas of hard spheres, <c>1 / (sqrt(2) pi d^2 n)</c>. </summary>
    /// <remarks>
    /// The exobase, where the <see cref="JeansEscape"/> starts, lies where the mean free path equals the <see cref="ScaleHeight"/>.
    /// <a href="https://en.wikipedia.org/wiki/Mean_free_path">wikipedia</a>
    /// </remarks>
    /// <param name="numberDensity"> Particles per volume, above zero, see <see cref="NumberDensity.IdealGas{N}"/>. </param>
    /// <param name="particleDiameter"> Kinetic diameter of a particle, above zero. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromNumberDensity<N>(N numberDensity, N particleDiameter)
        where N : IRootFunctions<N>
        =>
        N.One / (N.Sqrt(N.One + N.One) * N.Pi * particleDiameter * particleDiameter * numberDensity);
}
