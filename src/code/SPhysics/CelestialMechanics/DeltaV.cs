using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.CelestialMechanics;

/// <summary> Delta-v, the changes of speed of the impulsive burns that move a body from one orbit to another. </summary>
/// <remarks>
/// Each burn is the speed after it less the speed before it, so a burn that speeds the body up is positive and one that
/// brakes is negative. <a href="https://en.wikipedia.org/wiki/Delta-v">wikipedia</a>
/// </remarks>
public static class DeltaV
{
    /// <summary>
    /// Burns of the Hohmann transfer between two coplanar circular orbits, along the ellipse that touches both:
    /// <c>sqrt(G * M / r1) * (sqrt(2 * r2 / (r1 + r2)) - 1)</c> at the start and <c>sqrt(G * M / r2) * (1 - sqrt(2 * r1 / (r1 + r2)))</c> at the end.
    /// </summary>
    /// <remarks>
    /// The two-burn transfer of the least delta-v while the radii differ less than about 12 times; beyond that
    /// <see cref="BiElliptic{N}"/> can take less. Both burns are negative when the transfer goes down.
    /// <a href="https://en.wikipedia.org/wiki/Hohmann_transfer_orbit">wikipedia</a>
    /// </remarks>
    /// <param name="mass"> Mass of the central body. </param>
    /// <param name="initialRadius"> Radius of the initial circular orbit, above zero. </param>
    /// <param name="finalRadius"> Radius of the final circular orbit, above zero. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static (N First, N Second) Hohmann<N>(N mass, N initialRadius, N finalRadius, N gravitationalConstant)
        where N : IRootFunctions<N>
    {
        N transfer = SemiMajorAxis.FromApses(initialRadius, finalRadius);
        return (
            Burn(mass, initialRadius, transfer, gravitationalConstant, ontoEllipse: true),
            Burn(mass, finalRadius, transfer, gravitationalConstant, ontoEllipse: false));
    }

    /// <summary>
    /// Burns of the bi-elliptic transfer between two coplanar circular orbits: out along an ellipse to the intermediate
    /// radius, a burn there onto a second ellipse, and in along it to the final orbit.
    /// </summary>
    /// <remarks>
    /// With the intermediate radius far enough it takes less delta-v than <see cref="Hohmann{N}"/> once the radii differ
    /// more than about 12 times, and always beyond about 16 times, at the cost of a much longer flight.
    /// <a href="https://en.wikipedia.org/wiki/Bi-elliptic_transfer">wikipedia</a>
    /// </remarks>
    /// <param name="mass"> Mass of the central body. </param>
    /// <param name="initialRadius"> Radius of the initial circular orbit, above zero. </param>
    /// <param name="finalRadius"> Radius of the final circular orbit, above zero. </param>
    /// <param name="intermediateRadius">
    /// Radius of the far apocenter of both ellipses, at least the larger of the two radii; below it no such transfer
    /// exists and the burns mean nothing.
    /// </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static (N First, N Second, N Third) BiElliptic<N>(N mass, N initialRadius, N finalRadius, N intermediateRadius, N gravitationalConstant)
        where N : IRootFunctions<N>
    {
        N outward = SemiMajorAxis.FromApses(initialRadius, intermediateRadius);
        N inward = SemiMajorAxis.FromApses(finalRadius, intermediateRadius);
        return (
            Burn(mass, initialRadius, outward, gravitationalConstant, ontoEllipse: true),
            OrbitalVelocity.VisViva(mass, intermediateRadius, inward, gravitationalConstant) - OrbitalVelocity.VisViva(mass, intermediateRadius, outward, gravitationalConstant),
            Burn(mass, finalRadius, inward, gravitationalConstant, ontoEllipse: false));
    }

    /// <summary> Burn that turns the plane of an orbit by an angle at a point of the given speed, keeping the speed, <c>2 * v * |sin(di / 2)|</c>. </summary>
    /// <remarks>
    /// Its size, as the burn turns the velocity rather than lengthening it, so a turn either way costs the same. A plane
    /// change is cheapest where the body is slowest, at the apocenter.
    /// <a href="https://en.wikipedia.org/wiki/Orbital_inclination_change">wikipedia</a>
    /// </remarks>
    /// <param name="speed"> Speed of the body where it burns. </param>
    /// <param name="angle"> Angle between the old and the new plane, in radians, of either sign. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromInclinationChange<N>(N speed, N angle)
        where N : ITrigonometricFunctions<N>
        => N.CreateTruncating(2) * speed * N.Abs(N.Sin(angle / N.CreateTruncating(2)));

    // change between the circular speed at the radius and the speed of the ellipse of the semi-major axis there
    private static N Burn<N>(N mass, N radius, N semiMajorAxis, N gravitationalConstant, bool ontoEllipse)
        where N : IRootFunctions<N>
    {
        N circular = OrbitalVelocity.Circular(mass, radius, gravitationalConstant);
        N ellipse = OrbitalVelocity.VisViva(mass, radius, semiMajorAxis, gravitationalConstant);
        return ontoEllipse ? ellipse - circular : circular - ellipse;
    }
}
