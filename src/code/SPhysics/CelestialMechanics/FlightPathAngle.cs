using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry2D;

namespace SPhysics.CelestialMechanics;

/// <summary> Flight path angle, the angle of the velocity above the local horizontal, the direction perpendicular to the radius. </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Elliptic_orbit#Flight_path_angle">wikipedia</a></remarks>
public static class FlightPathAngle
{
    /// <summary> From the true anomaly, <c>tan(gamma) = e * sin(v) / (1 + e * cos(v))</c>. </summary>
    /// <remarks>
    /// The elevation of the tangent of the conic orbit above the perpendicular to the radius, see
    /// <see cref="Conic.TangentLine.Elevation"/>. Zero at the apsides, positive while the body recedes from the central body.
    /// </remarks>
    /// <param name="eccentricity"> Orbital eccentricity. </param>
    /// <param name="trueAnomaly"> True anomaly in radians. </param>
    /// <returns> Flight path angle in radians, in (-pi/2, pi/2) on the reachable part of the orbit. </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromTrueAnomaly<N>(N eccentricity, N trueAnomaly)
        where N : IFloatingPointIeee754<N>
        =>
        Conic.TangentLine.Elevation.FromPolarAngle(eccentricity, trueAnomaly);
}
