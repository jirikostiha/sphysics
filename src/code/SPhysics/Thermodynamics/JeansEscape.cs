using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Mechanics;

namespace SPhysics.Thermodynamics;

/// <summary> Jeans escape: the flux of gas particles fast enough to leave a body from the top of its atmosphere. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Jeans_escape">wikipedia</a> </remarks>
public static class JeansEscape
{
    public const string Name = "Jeans escape flux";
    public const string DefaultSymbol = "Φ";
    public const string Dimension = Length.Dimension + "-2 " + Time.Dimension + "-1";

    /// <summary>
    /// Particles leaving per area and time from the exobase, <c>n v_0 (1 + λ) e^(-λ) / (2 sqrt(pi))</c>: the upward flux of the
    /// tail of the Maxwell-Boltzmann distribution beyond the escape velocity.
    /// </summary>
    /// <remarks>
    /// Chamberlain 1963. A large parameter underflows the exponential to zero, the flux of a gas the body holds for good.
    /// <a href="https://en.wikipedia.org/wiki/Jeans_escape">wikipedia</a>
    /// </remarks>
    /// <param name="numberDensity"> Particles per volume at the exobase, zero or above. </param>
    /// <param name="mostProbableSpeed"> Most probable speed of the particles there, zero or above, see <see cref="Mechanics.Velocity.MostProbable{N}"/>. </param>
    /// <param name="jeansParameter"> Jeans escape parameter, zero or above, see <see cref="JeansParameter.FromVelocities{N}"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromJeansParameter<N>(N numberDensity, N mostProbableSpeed, N jeansParameter)
        where N : IExponentialFunctions<N>, IRootFunctions<N>, IFloatingPointConstants<N>
        =>
        numberDensity * mostProbableSpeed * (N.One + jeansParameter) * N.Exp(-jeansParameter) / ((N.One + N.One) * N.Sqrt(N.Pi));
}
