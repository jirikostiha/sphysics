using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Frequency quantity.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Frequency">wikipedia</a></remarks>
public static class Frequency
{
    public const string Name = "frequency";
    public const string DefaultSymbol = "f";
    public const string Dimension = Time.Dimension + "-1";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromPeriod<N>(N period)
        where N : INumberBase<N>
        =>
        N.One / period;

    /// <summary> Frequency of a rotation with the given angular velocity. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromAngularVelocity<N>(N angularVelocity)
        where N : ITrigonometricFunctions<N>
        =>
        angularVelocity / (N.CreateTruncating(2) * N.Pi);

    /// <summary> Natural frequency of a mass on a linear spring, <c>sqrt(k / m) / (2 * pi)</c>. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Harmonic_oscillator">wikipedia</a></remarks>
    /// <param name="springConstant"> Spring constant, the force of <see cref="Force.Elastic{N}"/> per displacement. </param>
    /// <param name="mass"> Mass on the spring. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Spring<N>(N springConstant, N mass)
        where N : IRootFunctions<N>, ITrigonometricFunctions<N>
        =>
        FromAngularVelocity(N.Sqrt(springConstant / mass));

    /// <summary> Frequency of a simple pendulum swinging at small angles, <c>sqrt(g / L) / (2 * pi)</c>. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Pendulum_(mechanics)">wikipedia</a>.
    /// Holds for small swings; at 23 degrees of amplitude the real frequency is 1 % lower.
    /// </remarks>
    /// <param name="length"> Length of the pendulum, from the pivot to the centre of the bob. </param>
    /// <param name="gravity"> Gravitational acceleration. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Pendulum<N>(N length, N gravity)
        where N : IRootFunctions<N>, ITrigonometricFunctions<N>
        =>
        FromAngularVelocity(N.Sqrt(gravity / length));
}
