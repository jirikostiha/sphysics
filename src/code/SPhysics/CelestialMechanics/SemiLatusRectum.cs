using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry2D;

namespace SPhysics.CelestialMechanics;

/// <summary> Semi-latus rectum of an orbit, the distance from the central body to the orbit perpendicular to the line of apsides. </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Conic_section#Conic_parameters">wikipedia</a>
/// Defined for every conic orbit: the ellipse, the parabola and the hyperbola.
/// </remarks>
public static class SemiLatusRectum
{
    /// <summary> From the semi-major axis and the eccentricity, <c>p = a * (1 - e^2)</c>. </summary>
    /// <remarks> Holds on a hyperbolic orbit too, whose semi-major axis is negative; a parabola needs <see cref="FromSpecificAngularMomentum{N}"/>. </remarks>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    /// <param name="eccentricity"> Orbital eccentricity. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromSemiMajorAxis<N>(N semiMajorAxis, N eccentricity)
        where N : INumberBase<N>
        =>
        Conic.SemiLatusRectum.Length.FromSemiMajorAxis(semiMajorAxis, eccentricity);

    /// <summary> From the specific angular momentum, <c>p = h^2 / (G * M)</c>. </summary>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="specificAngularMomentum"> Magnitude of the specific angular momentum, see <see cref="SpecificAngularMomentum"/>. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromSpecificAngularMomentum<N>(N mass, N specificAngularMomentum, N gravitationalConstant)
        where N : INumberBase<N>
    {
        if (NarrowFloat.Is<N>())
            return N.CreateTruncating(FromSpecificAngularMomentum(double.CreateTruncating(mass), double.CreateTruncating(specificAngularMomentum), double.CreateTruncating(gravitationalConstant)));

        return specificAngularMomentum * specificAngularMomentum / (gravitationalConstant * mass);
    }
}
