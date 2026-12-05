using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.CelestialMechanics;

/// <summary>
/// Sphere of influence, the region where the orbit of a small body is better described around the orbiting body than
/// around the central body it orbits; the patched conics of a trajectory switch between the two at its boundary.
/// </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Sphere_of_influence_(astrodynamics)">wikipedia</a>.
/// Laplace's criterion, unlike <see cref="HillSphere"/>, which bounds the stable orbits and is larger for a light body.
/// </remarks>
public static class SphereOfInfluence
{
    /// <summary> Radius of the sphere of influence of a body on an orbit, <c>a * (m / M)^(2/5)</c>. </summary>
    /// <remarks> Holds for a body much lighter than the central body. </remarks>
    /// <param name="mass"> Mass of the orbiting body. </param>
    /// <param name="centralMass"> Mass of the central body. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMasses<N>(N mass, N centralMass, N semiMajorAxis)
        where N : IPowerFunctions<N>
        =>
        semiMajorAxis * N.Pow(mass / centralMass, N.CreateTruncating(0.4));
}
