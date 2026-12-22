using System.Numerics;

namespace SPhysics.Mechanics;

/// <summary>Potential energy</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Potential_energy">wikipedia</a></remarks>
public static class PotentialEnergy
{
    public const string Name = "potential energy";
    public const string DefaultSymbol = "U";
    public const string Dimension = Energy.Dimension;

    /// <summary> Potential energy of a mass at the height in a uniform gravitational field, <c>m * g * h</c>. </summary>
    public static N FromHeight<N>(N mass, N gravity, N height)
        where N : IMultiplyOperators<N, N, N>
        =>
        mass * gravity * height;

    /// <summary> Elastic potential energy of a linear spring stretched or compressed by the displacement, <c>1/2 * k * x^2</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Elastic_energy">wikipedia</a></remarks>
    public static N Elastic<N>(N springConstant, N displacement)
        where N : INumberBase<N>
        =>
        springConstant * (displacement * displacement) / N.CreateChecked(2);
}
