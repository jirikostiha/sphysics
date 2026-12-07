using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry2D;

namespace SPhysics.CelestialMechanics;

/// <summary> Impact parameter, the distance of the central body from the incoming asymptote of a hyperbolic orbit. </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Hyperbolic_trajectory#Impact_parameter_and_the_distance_of_closest_approach">wikipedia</a>
/// The minor radius of the hyperbola, the distance by which the body would miss without gravity.
/// </remarks>
public static class ImpactParameter
{
    /// <summary> From the semi-major axis, <c>-a * sqrt(e^2 - 1)</c>. </summary>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit, negative on a hyperbolic one. </param>
    /// <param name="eccentricity"> Orbital eccentricity, e &gt; 1. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromSemiMajorAxis<N>(N semiMajorAxis, N eccentricity)
        where N : IRootFunctions<N>
        =>
        -semiMajorAxis * Hyperbola.AxisRatio.FromEccentricity(eccentricity);

    /// <summary> From the specific angular momentum and the hyperbolic excess velocity, <c>h / v</c>. </summary>
    /// <param name="specificAngularMomentum"> Magnitude of the specific angular momentum, see <see cref="SpecificAngularMomentum"/>. </param>
    /// <param name="excessVelocity"> Hyperbolic excess velocity, see <see cref="ExcessVelocity"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromExcessVelocity<N>(N specificAngularMomentum, N excessVelocity)
        where N : INumberBase<N>
        =>
        specificAngularMomentum / excessVelocity;
}
