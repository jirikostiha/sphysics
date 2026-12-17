using System.Numerics;
using SMath.Geometry3D;

namespace SPhysics.CelestialMechanics;

/// <summary> Jacobi constant, the one quantity a small body keeps in the circular restricted three-body problem. </summary>
/// <remarks>
/// In the frame that rotates with the two masses, as <see cref="LagrangePoint"/> takes it,
/// <c>C = n^2 * (x^2 + y^2) + 2 * G * (m1 / r1 + m2 / r2) - v^2</c>, where n is the angular velocity of the masses and
/// v the speed in that frame. As <c>v^2</c> cannot be negative, the body cannot reach the places where the rest is below
/// C: the zero-velocity surfaces bound where it may go.
/// <a href="https://en.wikipedia.org/wiki/Jacobi_integral">wikipedia</a>
/// </remarks>
public static class JacobiConstant
{
    /// <summary> Jacobi constant of a small body at the position with the velocity, both in the rotating frame. </summary>
    /// <param name="mass1"> Mass of the first, the larger body. </param>
    /// <param name="mass2"> Mass of the second body. </param>
    /// <param name="distance"> Distance between the two masses. </param>
    /// <param name="position"> Position of the small body from the barycenter, in the rotating frame. </param>
    /// <param name="velocity"> Velocity of the small body in the rotating frame. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static N FromStateVectors<N>(
        N mass1, N mass2, N distance, (N X, N Y, N Z) position, (N X, N Y, N Z) velocity, N gravitationalConstant)
        where N : IRootFunctions<N>
    {
        N total = mass1 + mass2;
        N angularVelocitySquared = gravitationalConstant * total / (distance * distance * distance);
        N first = -Barycenter.FromMasses(mass1, mass2, distance);
        N second = distance + first;
        N toFirst = GeometricVector3.Magnitude.FromCartesian((position.X - first, position.Y, position.Z));
        N toSecond = GeometricVector3.Magnitude.FromCartesian((position.X - second, position.Y, position.Z));
        return angularVelocitySquared * GeometricVector3.MagnitudeSquared.FromCartesian((position.X, position.Y, N.Zero))
            + N.CreateTruncating(2) * gravitationalConstant * (mass1 / toFirst + mass2 / toSecond)
            - GeometricVector3.MagnitudeSquared.FromCartesian(velocity);
    }
}
