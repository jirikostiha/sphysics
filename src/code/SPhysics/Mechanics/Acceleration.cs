using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Acceleration quantity</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Acceleration">wikipedia</a></remarks>
public static class Acceleration
{
    public const string Name = "acceleration";
    public const string DefaultSymbol = "a";
    public const string Dimension = Length.Dimension + " " + Time.Dimension + "-2";

    /// <summary> Acceleration as a change of velocity over a time span. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromVelocityChange<N>(N velocityChange, N time)
        where N : IDivisionOperators<N, N, N>
        =>
        velocityChange / time;

    /// <summary> Acceleration of a mass under a force, from Newton's second law. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromForce<N>(N force, N mass)
        where N : IDivisionOperators<N, N, N>
        =>
        force / mass;

    /// <summary> Centripetal acceleration of a body moving at the speed on a circle of the radius, <c>v^2 / r</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Centripetal_force">wikipedia</a></remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Centripetal<N>(N velocity, N radius)
        where N : IMultiplyOperators<N, N, N>, IDivisionOperators<N, N, N>
        =>
        velocity * velocity / radius;

    /// <summary>
    /// Tidal acceleration a body of the mass at the distance raises on the near and far points of a body of the radius,
    /// along the line between them, away from the centre of the latter: <c>2 * G * M * r / d^3</c>.
    /// </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Tidal_force">wikipedia</a>.
    /// The first term of the difference of the pulls at the point and at the centre, valid for <c>r</c> much smaller
    /// than <c>d</c>; the points perpendicular to the line are squeezed by half of it.
    /// See also <see cref="CelestialMechanics.RocheLimit"/>.
    /// </remarks>
    /// <param name="mass"> Mass of the body that raises the tides. </param>
    /// <param name="radius"> Distance of the point from the centre of the body that takes the tides. </param>
    /// <param name="distance"> Distance between the centres of the bodies. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Tidal<N>(N mass, N radius, N distance, N gravitationalConstant)
        where N : INumberBase<N>
    {
        if (NarrowFloat.Is<N>())
            return N.CreateTruncating(Tidal(double.CreateTruncating(mass), double.CreateTruncating(radius), double.CreateTruncating(distance), double.CreateTruncating(gravitationalConstant)));

        return N.CreateTruncating(2) * gravitationalConstant * mass * radius / (distance * distance * distance);
    }
}
