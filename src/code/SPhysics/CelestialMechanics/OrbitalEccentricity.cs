using System.Numerics;
using SPhysics.Mechanics;

namespace SPhysics.CelestialMechanics;

/// <summary>Orbital eccentricity</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Orbital_eccentricity">wikipedia</a></remarks>
public static class OrbitalEccentricity
{
    /// <summary>
    /// Eccentricity of the relative orbit of two bodies from its energy and angular momentum,
    /// <c>sqrt(1 + 2 * E * L^2 / (mu * alpha^2))</c>.
    /// </summary>
    /// <remarks>
    /// The radicand is <c>e^2</c>; on a circular orbit rounding can take it a little below 0, which gives 0 rather
    /// than NaN.
    /// </remarks>
    /// <param name="reducedMass"> Reduced mass of the two bodies, see <see cref="ReducedMass.FromMasses{N}"/>. </param>
    /// <param name="totalOrbitalEnergy"> Energy of the relative motion, kinetic plus potential. </param>
    /// <param name="angularMomentum"> Angular momentum of the relative motion. </param>
    /// <param name="inverseSquare"> Constant of the inverse square force, <c>G * m1 * m2</c> for gravity. </param>
    public static N FromOrbitalEnergy<N>(N reducedMass, N totalOrbitalEnergy, N angularMomentum, N inverseSquare)
        where N : IRootFunctions<N>, INumber<N>
    {
        if (NarrowFloat.Is<N>())
            return N.CreateTruncating(FromOrbitalEnergy(double.CreateTruncating(reducedMass), double.CreateTruncating(totalOrbitalEnergy), double.CreateTruncating(angularMomentum), double.CreateTruncating(inverseSquare)));

        return N.Sqrt(N.Max(N.Zero, N.One + N.CreateTruncating(2) * totalOrbitalEnergy * (angularMomentum * angularMomentum)
            / (reducedMass * (inverseSquare * inverseSquare))));
    }

    /// <summary> Eccentricity of an elliptic orbit from its apsides, <c>(r_a - r_p) / (r_a + r_p)</c>. </summary>
    /// <remarks> The inverse of <see cref="Apsis.Pericenter{N}"/> and <see cref="Apsis.Apocenter{N}"/>. </remarks>
    /// <param name="pericenter"> Distance of the pericenter. </param>
    /// <param name="apocenter"> Distance of the apocenter. </param>
    public static N FromApses<N>(N pericenter, N apocenter)
        where N : INumberBase<N>
        =>
        (apocenter - pericenter) / (apocenter + pericenter);
}
