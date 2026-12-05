using System.Numerics;

namespace SPhysics.CelestialMechanics;

/// <summary>Orbital eccentricity</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Orbital_eccentricity">wikipedia</a></remarks>
public static class OrbitalEccentricity
{
    public static N FromOrbitalEnergy<N>(N reducedMass, N totalOrbitalEnergy, N angularMomentum, N inverseSquare)
        where N : IRootFunctions<N>
        =>
        N.Sqrt(N.One + N.CreateTruncating(2) * totalOrbitalEnergy * (angularMomentum * angularMomentum)
            / (reducedMass * (inverseSquare * inverseSquare)));

    /// <summary> Eccentricity of an elliptic orbit from its apsides, <c>(r_a - r_p) / (r_a + r_p)</c>. </summary>
    /// <remarks> The inverse of <see cref="Apsis.Pericenter{N}"/> and <see cref="Apsis.Apocenter{N}"/>. </remarks>
    /// <param name="pericenter"> Distance of the pericenter. </param>
    /// <param name="apocenter"> Distance of the apocenter. </param>
    public static N FromApses<N>(N pericenter, N apocenter)
        where N : INumberBase<N>
        =>
        (apocenter - pericenter) / (apocenter + pericenter);
}
