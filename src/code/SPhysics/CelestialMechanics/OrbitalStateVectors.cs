using System.Numerics;
using SMath.Geometry2D;
using SMath.Geometry3D;

namespace SPhysics.CelestialMechanics;

/// <summary>Orbital state vectors, the position and velocity of a small body on its orbit around a central body.</summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Orbital_state_vectors">wikipedia</a>
/// <a href="https://en.wikipedia.org/wiki/Perifocal_coordinate_system">wikipedia</a>
/// The vectors are perifocal: the central body is in the origin, X points to the pericenter and Y follows the motion.
/// </remarks>
public static class OrbitalStateVectors
{
    /// <summary>Perifocal position on the orbit, (a * (cos(E) - e), b * sin(E)).</summary>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <param name="eccentricAnomaly"> Eccentric anomaly in radians, see <see cref="EccentricAnomaly.FromMeanAnomaly{N}"/>. </param>
    public static (N X, N Y) Position<N>(N semiMajorAxis, N eccentricity, N eccentricAnomaly)
        where N : IFloatingPointIeee754<N>
    {
        (N sin, N cos) = N.SinCos(eccentricAnomaly);
        return (semiMajorAxis * (cos - eccentricity), semiMajorAxis * Ellipse.AxisRatio.FromEccentricity(eccentricity) * sin);
    }

    /// <summary>Perifocal velocity on the orbit, sqrt(G * M / a) / (1 - e * cos(E)) * (-sin(E), sqrt(1 - e^2) * cos(E)).</summary>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    /// <param name="eccentricity"> Orbital eccentricity, 0 &lt;= e &lt; 1. </param>
    /// <param name="eccentricAnomaly"> Eccentric anomaly in radians, see <see cref="EccentricAnomaly.FromMeanAnomaly{N}"/>. </param>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static (N X, N Y) Velocity<N>(N semiMajorAxis, N eccentricity, N eccentricAnomaly, N mass, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        (N sin, N cos) = N.SinCos(eccentricAnomaly);
        N speed = OrbitalVelocity.Circular(mass, semiMajorAxis, gravitationalConstant) / (N.One - eccentricity * cos);
        return (-speed * sin, speed * Ellipse.AxisRatio.FromEccentricity(eccentricity) * cos);
    }

    /// <summary>Rotates a perifocal vector into the reference frame by the orientation elements of the orbit, R_z(Omega) * R_x(i) * R_z(omega).</summary>
    /// <param name="perifocal"> Perifocal position or velocity. </param>
    /// <param name="longitudeOfAscendingNode"> Longitude of the ascending node in radians. </param>
    /// <param name="inclination"> Inclination in radians. </param>
    /// <param name="argumentOfPericenter"> Argument of the pericenter in radians. </param>
    public static (N X, N Y, N Z) ToReferenceFrame<N>((N X, N Y) perifocal, N longitudeOfAscendingNode, N inclination, N argumentOfPericenter)
        where N : IFloatingPointIeee754<N>
    {
        (N sinInclination, N cosInclination) = N.SinCos(inclination);

        // the perifocal vector turned by the argument of the pericenter within the orbital plane, tilted about
        // the line of nodes and turned by the longitude of the node about the Z axis
        var inPlane = GeometricVector2.Rotation.FromCartesian(perifocal, argumentOfPericenter);
        var turned = GeometricVector2.Rotation.FromCartesian((inPlane.X, inPlane.Y * cosInclination), longitudeOfAscendingNode);

        return (turned.X, turned.Y, inPlane.Y * sinInclination);
    }

    /// <summary> Position and velocity in the reference frame from the orbital elements, on every conic orbit. </summary>
    /// <remarks>
    /// The perifocal state <c>r = p / (1 + e * cos(v)) * (cos(v), sin(v))</c> and <c>v = sqrt(G * M / p) * (-sin(v), e + cos(v))</c>
    /// turned by <see cref="ToReferenceFrame{N}"/>; the inverse of <see cref="OrbitalElements"/>.
    /// </remarks>
    /// <param name="semiLatusRectum"> Semi-latus rectum, see <see cref="SemiLatusRectum"/>; finite on a parabola, unlike the semi-major axis. </param>
    /// <param name="eccentricity"> Orbital eccentricity. </param>
    /// <param name="inclination"> Inclination in radians. </param>
    /// <param name="longitudeOfAscendingNode"> Longitude of the ascending node in radians. </param>
    /// <param name="argumentOfPericenter"> Argument of the pericenter in radians. </param>
    /// <param name="trueAnomaly"> True anomaly in radians. </param>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static ((N X, N Y, N Z) Position, (N X, N Y, N Z) Velocity) FromOrbitalElements<N>(
        N semiLatusRectum, N eccentricity, N inclination, N longitudeOfAscendingNode, N argumentOfPericenter, N trueAnomaly, N mass, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        var position = GeometricVector2.Cartesian.FromPolar(OrbitalRadius.FromTrueAnomaly(semiLatusRectum, eccentricity, trueAnomaly), trueAnomaly);

        // the radial and transverse components turned by the true anomaly into the perifocal axes
        var velocity = GeometricVector2.Rotation.FromCartesian(
            (OrbitalVelocity.Radial(mass, semiLatusRectum, eccentricity, trueAnomaly, gravitationalConstant),
             OrbitalVelocity.Transverse(mass, semiLatusRectum, eccentricity, trueAnomaly, gravitationalConstant)),
            trueAnomaly);

        return (
            ToReferenceFrame(position, longitudeOfAscendingNode, inclination, argumentOfPericenter),
            ToReferenceFrame(velocity, longitudeOfAscendingNode, inclination, argumentOfPericenter));
    }

    /// <summary> Position and velocity after a time, by Kepler's problem on any conic orbit, from the position and velocity of a body in space. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Universal_variable_formulation">wikipedia</a>
    /// Solves <see cref="UniversalAnomaly.FromTime{N}"/> and applies the <see cref="LagrangeCoefficients"/>; exact for two bodies,
    /// with no error accumulated over a long time.
    /// </remarks>
    /// <param name="position"> Position relative to the central body. </param>
    /// <param name="velocity"> Velocity relative to the central body. </param>
    /// <param name="time"> Time to propagate by, negative into the past. </param>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static ((N X, N Y, N Z) Position, (N X, N Y, N Z) Velocity) Propagate<N>(
        (N X, N Y, N Z) position, (N X, N Y, N Z) velocity, N time, N mass, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        N initialDistance = GeometricVector3.Magnitude.FromCartesian(position);
        N radialVelocity = GeometricVector3.DotProduct.FromCartesian(position, velocity) / initialDistance;
        N reciprocalSemiMajorAxis = N.CreateTruncating(2) / initialDistance
            - GeometricVector3.MagnitudeSquared.FromCartesian(velocity) / (gravitationalConstant * mass);

        N anomaly = UniversalAnomaly.FromTime(mass, initialDistance, radialVelocity, reciprocalSemiMajorAxis, time, gravitationalConstant);
        var (f, g) = LagrangeCoefficients.Position(mass, initialDistance, anomaly, reciprocalSemiMajorAxis, time, gravitationalConstant);
        (N X, N Y, N Z) finalPosition = (
            f * position.X + g * velocity.X,
            f * position.Y + g * velocity.Y,
            f * position.Z + g * velocity.Z);

        N distance = GeometricVector3.Magnitude.FromCartesian(finalPosition);
        var (fDot, gDot) = LagrangeCoefficients.Velocity(mass, initialDistance, distance, anomaly, reciprocalSemiMajorAxis, gravitationalConstant);

        return (
            finalPosition,
            (fDot * position.X + gDot * velocity.X,
             fDot * position.Y + gDot * velocity.Y,
             fDot * position.Z + gDot * velocity.Z));
    }

    /// <summary> Position and velocity after a time, by Kepler's problem on any conic orbit, from the position and velocity of a body in a plane. </summary>
    /// <remarks> See the overload in space. </remarks>
    /// <param name="position"> Position relative to the central body. </param>
    /// <param name="velocity"> Velocity relative to the central body. </param>
    /// <param name="time"> Time to propagate by, negative into the past. </param>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static ((N X, N Y) Position, (N X, N Y) Velocity) Propagate<N>(
        (N X, N Y) position, (N X, N Y) velocity, N time, N mass, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        var state = Propagate((position.X, position.Y, N.Zero), (velocity.X, velocity.Y, N.Zero), time, mass, gravitationalConstant);
        return ((state.Position.X, state.Position.Y), (state.Velocity.X, state.Velocity.Y));
    }
}
