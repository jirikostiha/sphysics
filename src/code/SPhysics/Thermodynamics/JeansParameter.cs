using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Thermodynamics;

/// <summary> Jeans escape parameter: how many times the escape energy exceeds the thermal energy of a gas particle. </summary>
/// <remarks> <a href="https://en.wikipedia.org/wiki/Jeans_escape">wikipedia</a> </remarks>
public static class JeansParameter
{
    public const string Name = "Jeans escape parameter";
    public const string DefaultSymbol = "λ";
    public const string Dimension = "1";

    /// <summary> Jeans escape parameter from the escape velocity and the most probable speed of the particles, <c>(v_esc / v_0)^2</c>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Jeans_escape">wikipedia</a> </remarks>
    /// <param name="escapeVelocity"> Escape velocity at the exobase, zero or above. </param>
    /// <param name="mostProbableSpeed"> Most probable speed of the particles there, above zero, see <see cref="Mechanics.Velocity.MostProbable{N}"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromVelocities<N>(N escapeVelocity, N mostProbableSpeed)
        where N : IMultiplyOperators<N, N, N>, IDivisionOperators<N, N, N>
    {
        N ratio = escapeVelocity / mostProbableSpeed;
        return ratio * ratio;
    }

    /// <summary> Jeans escape parameter from the mass of the body, <c>G M m / (k T r)</c>, the same value as <see cref="FromVelocities{N}"/>. </summary>
    /// <remarks> <a href="https://en.wikipedia.org/wiki/Jeans_escape">wikipedia</a> </remarks>
    /// <param name="mass"> Mass of the body, zero or above. </param>
    /// <param name="distance"> Distance of the exobase from the centre of the body, above zero. </param>
    /// <param name="temperature"> Temperature of the gas at the exobase, above zero. </param>
    /// <param name="particleMass"> Mass of one particle, zero or above. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    /// <param name="boltzmannConstant"> Boltzmann constant, in the real world <see cref="BoltzmannConstant.Value"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromMass<N>(N mass, N distance, N temperature, N particleMass, N gravitationalConstant, N boltzmannConstant)
        where N : IMultiplyOperators<N, N, N>, IDivisionOperators<N, N, N>
        =>
        gravitationalConstant * mass / distance * (particleMass / (boltzmannConstant * temperature));
}
