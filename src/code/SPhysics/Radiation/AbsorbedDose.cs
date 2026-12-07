using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Mechanics;

namespace SPhysics.Radiation;

/// <summary>Absorbed dose of ionizing radiation.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Absorbed_dose">wikipedia</a></remarks>
public static class AbsorbedDose
{
    public const string Name = "absorbed dose of ionizing radiation";
    public const string DefaultSymbol = "D";
    public const string Dimension = Length.Dimension + "+2 " + Time.Dimension + "-2"; //J * kg-1

    /// <summary> Absorbed dose as the energy deposited per unit mass. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromEnergy<N>(N energy, N mass)
        where N : IDivisionOperators<N, N, N>
        =>
        energy / mass;
}
