using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Mass quantity.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Mass">wikipedia</a></remarks>
public static class Mass
{
    public const string Name = "mass";
    public const string DefaultSymbol = "m";
    public const string Dimension = "M";

    //from average density
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromVolume<N>(N volume, N density)
        where N : IMultiplyOperators<N, N, N>
        =>
        volume * density;

    /// <summary> Mass of a body that another one attracts by the given gravitational force, <c>|F| * r^2 / (G * m2)</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Newton%27s_law_of_universal_gravitation">wikipedia</a></remarks>
    /// <param name="force"> Force between the bodies, of either sign; <see cref="Gravitation.GravitationalForce"/> gives a negative one. </param>
    /// <param name="distance"> Distance of the bodies. </param>
    /// <param name="mass2"> Mass of the other body. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromGravitation<N>(N force, N distance, N mass2, N gravitationalConstant)
        where N : INumberBase<N>
    {
        if (NarrowFloat.Is<N>())
            return N.CreateTruncating(FromGravitation(double.CreateTruncating(force), double.CreateTruncating(distance), double.CreateTruncating(mass2), double.CreateTruncating(gravitationalConstant)));

        return N.Abs(force) * (distance * distance) / (mass2 * gravitationalConstant);
    }

    /// <summary> Mass of a body accelerated by the given force, from Newton's second law. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromForce<N>(N force, N acceleration)
        where N : IDivisionOperators<N, N, N>
        =>
        force / acceleration;
}
