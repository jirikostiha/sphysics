using System.Numerics;
using SMath.Functions1;

namespace SPhysics.CelestialMechanics;

/// <summary>
/// Universal anomaly chi, the variable of Kepler's problem that covers the elliptic, parabolic and hyperbolic orbit alike,
/// <c>d(chi)/dt = sqrt(G * M) / r</c>.
/// </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Universal_variable_formulation">wikipedia</a>
/// It is <c>sqrt(a) * dE</c> on an ellipse, <c>sqrt(-a) * dH</c> on a hyperbola and <c>sqrt(p) * dD</c> on a parabola,
/// counted from the initial state. The Stumpff functions <see cref="Stumpff2"/> and <see cref="Stumpff3"/> carry it across the cases.
/// </remarks>
public static class UniversalAnomaly
{
    private const int MaxIterations = 64;

    // order of Laguerre's method, 5 as recommended by Conway
    private const int Order = 5;

    /// <summary>
    /// From the time since the initial state, the solution of the universal Kepler's equation
    /// <c>sqrt(G * M) * t = r0 * vr0 / sqrt(G * M) * chi^2 * c2(z) + (1 - alpha * r0) * chi^3 * c3(z) + r0 * chi</c>, <c>z = alpha * chi^2</c>.
    /// </summary>
    /// <remarks>
    /// Solved by the Laguerre-Conway method, which converges from any starting guess on every conic, to the full precision of
    /// <typeparamref name="N"/>.
    /// <a href="https://doi.org/10.1007/BF01230852">Conway 1986</a>
    /// </remarks>
    /// <param name="mass"> Mass of the central body; the sum of both masses for a body that is not small. </param>
    /// <param name="distance"> Initial distance from the central body. </param>
    /// <param name="radialVelocity"> Initial radial velocity, positive away from the central body. </param>
    /// <param name="reciprocalSemiMajorAxis"> Reciprocal of the semi-major axis alpha = 2 / r0 - v0^2 / (G * M): positive on an ellipse, zero on a parabola, negative on a hyperbola. </param>
    /// <param name="time"> Time since the initial state, negative into the past. </param>
    /// <param name="gravitationalConstant"> Gravitational constant, in the real world <see cref="GravitationalConstant.Value"/>. </param>
    public static N FromTime<N>(N mass, N distance, N radialVelocity, N reciprocalSemiMajorAxis, N time, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        N rootMu = N.Sqrt(gravitationalConstant * mass);
        N along = distance * radialVelocity / rootMu;
        N slope = N.One - reciprocalSemiMajorAxis * distance;
        N target = rootMu * time;

        N anomaly = StartingGuess(distance, radialVelocity, reciprocalSemiMajorAxis, time, rootMu);

        N order = N.CreateTruncating(Order);
        for (int i = 0; i < MaxIterations; i++)
        {
            N z = reciprocalSemiMajorAxis * anomaly * anomaly;
            N c2 = Stumpff2.Eval(z);
            N c3 = Stumpff3.Eval(z);

            N value = along * anomaly * anomaly * c2 + slope * anomaly * anomaly * anomaly * c3 + distance * anomaly - target;
            N derivative = along * anomaly * (N.One - z * c3) + slope * anomaly * anomaly * c2 + distance;
            N curvature = along * (N.One - z * c2) + slope * anomaly * (N.One - z * c3);

            N discriminant = N.Abs((order - N.One) * (order - N.One) * derivative * derivative - order * (order - N.One) * value * curvature);
            N step = order * value / (derivative + N.CopySign(N.Sqrt(discriminant), derivative));
            N next = anomaly - step;

            if (N.Abs(next - anomaly) <= N.CreateTruncating(4) * Ulp(next) || !N.IsFinite(next))
            {
                anomaly = next;
                break;
            }

            anomaly = next;
        }

        return anomaly;
    }

    // the anomaly of the mean motion on an ellipse; on a hyperbola the logarithmic growth far away (Vallado, algorithm 8),
    // which keeps sinh of the first iterate finite; along the initial speed otherwise
    private static N StartingGuess<N>(N distance, N radialVelocity, N reciprocalSemiMajorAxis, N time, N rootMu)
        where N : IFloatingPointIeee754<N>
    {
        if (reciprocalSemiMajorAxis > N.Zero)
            return rootMu * reciprocalSemiMajorAxis * time;

        N linear = rootMu * time / distance;
        if (reciprocalSemiMajorAxis == N.Zero)
            return linear;

        N rootA = N.Sqrt(-N.One / reciprocalSemiMajorAxis);
        N sign = N.CopySign(N.One, time);
        N ratio = -N.CreateTruncating(2) * rootMu * rootMu * reciprocalSemiMajorAxis * time
            / (distance * radialVelocity + sign * rootMu * rootA * (N.One - distance * reciprocalSemiMajorAxis));
        N logarithmic = sign * rootA * N.Log(ratio);

        // the logarithm exists only where the ratio is positive and only tightens the bound of the linear guess
        return N.IsFinite(logarithmic) && N.Abs(logarithmic) < N.Abs(linear) ? logarithmic : linear;
    }

    // the distance to the next representable number above |x|
    internal static N Ulp<N>(N x)
        where N : IFloatingPointIeee754<N>
    {
        N magnitude = N.Abs(x);
        return N.BitIncrement(magnitude) - magnitude;
    }
}
