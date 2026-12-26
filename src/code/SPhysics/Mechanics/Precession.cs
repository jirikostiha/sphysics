using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.CelestialMechanics;

namespace SPhysics.Mechanics;

/// <summary> Precession, the turning of the axis of rotation of a spinning body, or of the plane and the apses of an orbit. </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Precession">wikipedia</a></remarks>
public static class Precession
{
    /// <summary>
    /// Angular velocity of the precession of a fast spinning top under a torque perpendicular to its spin, <c>Omega = tau / L</c>.
    /// </summary>
    /// <remarks>
    /// It holds while the angular momentum of the spin dominates the one of the precession itself.
    /// <a href="https://en.wikipedia.org/wiki/Precession#Torque-induced">wikipedia</a>
    /// </remarks>
    /// <param name="torque"> Torque perpendicular to the spin axis, for a top in gravity its weight times the lever arm. </param>
    /// <param name="spinAngularMomentum"> Angular momentum of the spin. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Gyroscopic<N>(N torque, N spinAngularMomentum)
        where N : IDivisionOperators<N, N, N>
        =>
        torque / spinAngularMomentum;

    /// <summary>
    /// Angular velocity of the free precession of a symmetric body, seen in the frame of the body,
    /// <c>Omega = (I_3 - I_1) / I_1 * omega_3</c>.
    /// </summary>
    /// <remarks>
    /// Without a torque the angular velocity circles the symmetry axis at this rate; positive for an oblate body, in the
    /// sense of its spin. <a href="https://en.wikipedia.org/wiki/Euler%27s_equations_(rigid_body_dynamics)#Torque-free_precessions">wikipedia</a>
    /// </remarks>
    /// <param name="axialMoment"> Moment of inertia about the symmetry axis. </param>
    /// <param name="transverseMoment"> Moment of inertia about an axis perpendicular to the symmetry axis. </param>
    /// <param name="axialAngularVelocity"> Component of the angular velocity along the symmetry axis. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N TorqueFree<N>(N axialMoment, N transverseMoment, N axialAngularVelocity)
        where N : INumberBase<N>
        =>
        (axialMoment - transverseMoment) / transverseMoment * axialAngularVelocity;

    /// <summary>
    /// Angular velocity of the nodal precession of an orbit around an oblate body, the turning of its ascending node,
    /// <c>-3/2 * n * J2 * (R / p)^2 * cos(i)</c>.
    /// </summary>
    /// <remarks>
    /// The equatorial bulge turns the plane of the orbit about the axis of the body: backward for a prograde orbit,
    /// forward for a retrograde one, as a sun-synchronous orbit uses. The secular rate of the first order in J2.
    /// <a href="https://en.wikipedia.org/wiki/Nodal_precession">wikipedia</a>
    /// </remarks>
    /// <param name="mass"> Mass of the central body. </param>
    /// <param name="equatorialRadius"> Equatorial radius of the central body. </param>
    /// <param name="j2"> Second zonal harmonic of the central body, its oblateness, 1.08263e-3 for the Earth. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    /// <param name="eccentricity"> Eccentricity of the orbit. </param>
    /// <param name="inclination"> Inclination of the orbit to the equator, in radians. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static N Nodal<N>(N mass, N equatorialRadius, N j2, N semiMajorAxis, N eccentricity, N inclination, N gravitationalConstant)
        where N : IRootFunctions<N>, ITrigonometricFunctions<N>
        => -N.CreateTruncating(1.5) * OblatenessRate(mass, equatorialRadius, j2, semiMajorAxis, eccentricity, gravitationalConstant) * N.Cos(inclination);

    /// <summary>
    /// Angular velocity of the apsidal precession of an orbit around an oblate body, the turning of its pericenter in
    /// the plane of the orbit, <c>3/4 * n * J2 * (R / p)^2 * (5 * cos(i)^2 - 1)</c>.
    /// </summary>
    /// <remarks>
    /// It stops at the critical inclination of about 63.4 degrees, which a Molniya orbit keeps so that its apocenter
    /// stays over the same latitude. The secular rate of the first order in J2.
    /// <a href="https://en.wikipedia.org/wiki/Apsidal_precession">wikipedia</a>
    /// </remarks>
    /// <param name="mass"> Mass of the central body. </param>
    /// <param name="equatorialRadius"> Equatorial radius of the central body. </param>
    /// <param name="j2"> Second zonal harmonic of the central body, its oblateness, 1.08263e-3 for the Earth. </param>
    /// <param name="semiMajorAxis"> Semi-major axis of the orbit. </param>
    /// <param name="eccentricity"> Eccentricity of the orbit. </param>
    /// <param name="inclination"> Inclination of the orbit to the equator, in radians. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static N Apsidal<N>(N mass, N equatorialRadius, N j2, N semiMajorAxis, N eccentricity, N inclination, N gravitationalConstant)
        where N : IRootFunctions<N>, ITrigonometricFunctions<N>
    {
        N cosine = N.Cos(inclination);
        return N.CreateTruncating(0.75) * OblatenessRate(mass, equatorialRadius, j2, semiMajorAxis, eccentricity, gravitationalConstant)
            * (N.CreateTruncating(5) * cosine * cosine - N.One);
    }

    // n * J2 * (R / p)^2, the common factor of the precessions of the oblateness
    private static N OblatenessRate<N>(N mass, N equatorialRadius, N j2, N semiMajorAxis, N eccentricity, N gravitationalConstant)
        where N : IRootFunctions<N>
    {
        N ratio = equatorialRadius / SemiLatusRectum.FromSemiMajorAxis(semiMajorAxis, eccentricity);
        return MeanMotion.FromSemiMajorAxis(mass, N.Zero, semiMajorAxis, gravitationalConstant) * j2 * ratio * ratio;
    }
}
