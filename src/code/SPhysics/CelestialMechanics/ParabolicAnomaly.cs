using System.Numerics;

namespace SPhysics.CelestialMechanics;

/// <summary> Parabolic anomaly D = tan(v/2), the variable that places a body on its parabolic orbit. </summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Parabolic_trajectory#Barker's_equation">wikipedia</a></remarks>
public static class ParabolicAnomaly
{
    /// <summary> From the true anomaly, <c>D = tan(v/2)</c>. </summary>
    /// <remarks> The inverse of <see cref="TrueAnomaly.FromParabolicAnomaly{N}"/>. </remarks>
    /// <param name="trueAnomaly"> True anomaly in radians, in (-pi, pi). </param>
    public static N FromTrueAnomaly<N>(N trueAnomaly)
        where N : ITrigonometricFunctions<N>
        =>
        N.Tan(trueAnomaly / N.CreateTruncating(2));

    /// <summary> From the time since the pericenter, the solution of Barker's equation <c>t = sqrt(p^3 / (G * M)) / 2 * (D + D^3 / 3)</c>. </summary>
    /// <remarks>
    /// The inverse of <see cref="TimeOfFlight.FromParabolicAnomaly{N}"/>. The cubic <c>D^3 + 3 * D = 2 * B</c>, with
    /// <c>B = 3 * sqrt(G * M / p^3) * t</c>, has the single real root <c>D = 2 * sinh(asinh(B) / 3)</c>, exact and odd in time.
    /// </remarks>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="semiLatusRectum"> Semi-latus rectum of the orbit, twice the distance of the pericenter. </param>
    /// <param name="time"> Time since the pericenter passage, negative before it. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static N FromTime<N>(N mass, N semiLatusRectum, N time, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        N b = N.CreateTruncating(3) * N.Sqrt(gravitationalConstant * mass / (semiLatusRectum * semiLatusRectum * semiLatusRectum)) * time;
        return N.CreateTruncating(2) * N.Sinh(N.Asinh(b) / N.CreateTruncating(3));
    }
}
