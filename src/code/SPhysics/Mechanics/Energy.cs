using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Energy quantity</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Energy">wikipedia</a></remarks>
public static class Energy
{
    public const string Name = "energy";
    public const string DefaultSymbol = "E";
    public const string Dimension = Mass.Dimension + " " + Length.Dimension + "+2 " + Time.Dimension + "-2";

    /// <summary> Energy of a photon of the given frequency, the Planck relation <c>h * f</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Planck_relation">wikipedia</a></remarks>
    /// <param name="frequency"> Frequency of the photon. </param>
    /// <param name="planckConstant"> Planck constant, <see cref="PlanckConstant.Value"/> in real world. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromFrequency<N>(N frequency, N planckConstant)
        where N : IMultiplyOperators<N, N, N>
        =>
        planckConstant * frequency;

    /// <summary> Rest energy of the given mass, the mass-energy equivalence <c>m * c^2</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Mass%E2%80%93energy_equivalence">wikipedia</a></remarks>
    /// <param name="mass"> Rest mass. </param>
    /// <param name="speedOfLight"> Speed of light, <see cref="SpeedOfLight.Value"/> in real world. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMass<N>(N mass, N speedOfLight)
        where N : IMultiplyOperators<N, N, N>
        =>
        mass * speedOfLight * speedOfLight;
}
