using System.Numerics;
using SMath.Functions1;

namespace SPhysics.CelestialMechanics;

/// <summary>
/// Lagrange coefficients f, g and their rates, which carry the initial state of a body along its Kepler orbit,
/// <c>r = f * r0 + g * v0</c> and <c>v = f' * r0 + g' * v0</c>.
/// </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Universal_variable_formulation">wikipedia</a>
/// Expressed by the universal anomaly, see <see cref="UniversalAnomaly"/>, so they hold on every conic orbit.
/// </remarks>
public static class LagrangeCoefficients
{
    /// <summary> Coefficients of the position, <c>f = 1 - chi^2 / r0 * c2(z)</c> and <c>g = t - chi^3 / sqrt(G * M) * c3(z)</c>. </summary>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="initialDistance"> Initial distance from the central body. </param>
    /// <param name="universalAnomaly"> Universal anomaly after the time, see <see cref="UniversalAnomaly.FromTime{N}"/>. </param>
    /// <param name="reciprocalSemiMajorAxis"> Reciprocal of the semi-major axis, zero on a parabola. </param>
    /// <param name="time"> Time since the initial state. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static (N F, N G) Position<N>(N mass, N initialDistance, N universalAnomaly, N reciprocalSemiMajorAxis, N time, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        N square = universalAnomaly * universalAnomaly;
        N z = reciprocalSemiMajorAxis * square;

        return (
            N.One - square / initialDistance * Stumpff2.Eval(z),
            time - square * universalAnomaly / N.Sqrt(gravitationalConstant * mass) * Stumpff3.Eval(z));
    }

    /// <summary>
    /// Coefficients of the velocity, the rates of the position ones, <c>f' = sqrt(G * M) / (r * r0) * chi * (z * c3(z) - 1)</c>
    /// and <c>g' = 1 - chi^2 / r * c2(z)</c>.
    /// </summary>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="initialDistance"> Initial distance from the central body. </param>
    /// <param name="distance"> Distance from the central body after the time, from the position of <see cref="Position{N}"/>. </param>
    /// <param name="universalAnomaly"> Universal anomaly after the time, see <see cref="UniversalAnomaly.FromTime{N}"/>. </param>
    /// <param name="reciprocalSemiMajorAxis"> Reciprocal of the semi-major axis, zero on a parabola. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static (N FDot, N GDot) Velocity<N>(N mass, N initialDistance, N distance, N universalAnomaly, N reciprocalSemiMajorAxis, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        N square = universalAnomaly * universalAnomaly;
        N z = reciprocalSemiMajorAxis * square;

        return (
            N.Sqrt(gravitationalConstant * mass) / (distance * initialDistance) * universalAnomaly * (z * Stumpff3.Eval(z) - N.One),
            N.One - square / distance * Stumpff2.Eval(z));
    }
}
