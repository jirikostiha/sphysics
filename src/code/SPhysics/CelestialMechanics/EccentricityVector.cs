using System.Numerics;
using SMath.Geometry2D;
using SMath.Geometry3D;

namespace SPhysics.CelestialMechanics;

/// <summary>
/// Eccentricity vector, constant along a Kepler orbit, pointing from the central body to the pericenter,
/// its magnitude the orbital eccentricity.
/// </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Eccentricity_vector">wikipedia</a></remarks>
public static class EccentricityVector
{
    /// <summary> Of a body in a plane, <c>e = ((v^2 - G * M / r) * r - (r . v) * v) / (G * M)</c>. </summary>
    /// <param name="position"> Position relative to the central body. </param>
    /// <param name="velocity"> Velocity relative to the central body. </param>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static (N X, N Y) FromStateVectors<N>((N X, N Y) position, (N X, N Y) velocity, N mass, N gravitationalConstant)
        where N : IRootFunctions<N>
    {
        N standardGravitationalParameter = gravitationalConstant * mass;
        N radial = GeometricVector2.DotProduct.FromCartesian(velocity, velocity)
            - standardGravitationalParameter / GeometricVector2.Magnitude.FromCartesian(position);
        N along = GeometricVector2.DotProduct.FromCartesian(position, velocity);

        return (
            (radial * position.X - along * velocity.X) / standardGravitationalParameter,
            (radial * position.Y - along * velocity.Y) / standardGravitationalParameter);
    }

    /// <summary> Of a body in space, <c>e = v x h / (G * M) - r / |r|</c>. </summary>
    /// <param name="position"> Position relative to the central body. </param>
    /// <param name="velocity"> Velocity relative to the central body. </param>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static (N X, N Y, N Z) FromStateVectors<N>((N X, N Y, N Z) position, (N X, N Y, N Z) velocity, N mass, N gravitationalConstant)
        where N : IRootFunctions<N>
    {
        N standardGravitationalParameter = gravitationalConstant * mass;
        N distance = GeometricVector3.Magnitude.FromCartesian(position);
        var turn = GeometricVector3.CrossProduct.FromCartesian(velocity, SpecificAngularMomentum.FromStateVectors(position, velocity));

        return (
            turn.X / standardGravitationalParameter - position.X / distance,
            turn.Y / standardGravitationalParameter - position.Y / distance,
            turn.Z / standardGravitationalParameter - position.Z / distance);
    }
}
