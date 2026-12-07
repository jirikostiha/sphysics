using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Volumetric mass density or specific mass.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Density">wikipedia</a></remarks>
public static class Density
{
    public const string Name = "density";
    public const string DefaultSymbol = "ρ";
    public const string Dimension = Mass.Dimension + " " + Length.Dimension + "-3";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Average<N>(N volume, N mass)
        where N : IDivisionOperators<N, N, N>
        =>
        mass / volume;
}
