using System.Numerics;

namespace SPhysics.CelestialMechanics;

/// <summary>
/// Lagrange points, the five places where a small body keeps its place among two masses on circular orbits around each
/// other: their pulls and the centrifugal force of the rotating frame cancel there.
/// </summary>
/// <remarks>
/// The circular restricted three-body problem. The points are given in the frame that rotates with the two masses,
/// from their barycenter, the first axis pointing from the first mass to the second and the second axis in the sense
/// of their motion. L1, L2 and L3 lie on the line through the masses and are unstable; L4 and L5 make an equilateral
/// triangle with them and are stable while the second mass is below about 1/25 of the whole.
/// <a href="https://en.wikipedia.org/wiki/Lagrange_point">wikipedia</a>
/// </remarks>
public static class LagrangePoint
{
    /// <summary> L1, between the two masses. </summary>
    /// <param name="mass1"> Mass of the first, the larger body. </param>
    /// <param name="mass2"> Mass of the second body. </param>
    /// <param name="distance"> Distance between the two masses. </param>
    public static (N X, N Y) L1<N>(N mass1, N mass2, N distance)
        where N : IFloatingPointIeee754<N>
    {
        N mu = MassRatio(mass1, mass2);
        return (distance * Collinear(mu, N.One - mu - Hill(mass1, mass2), -mu, N.One - mu), N.Zero);
    }

    /// <summary> L2, beyond the second mass. </summary>
    /// <param name="mass1"> Mass of the first, the larger body. </param>
    /// <param name="mass2"> Mass of the second body. </param>
    /// <param name="distance"> Distance between the two masses. </param>
    public static (N X, N Y) L2<N>(N mass1, N mass2, N distance)
        where N : IFloatingPointIeee754<N>
    {
        N mu = MassRatio(mass1, mass2);
        return (distance * Collinear(mu, N.One - mu + Hill(mass1, mass2), N.One - mu, N.CreateTruncating(2)), N.Zero);
    }

    /// <summary> L3, beyond the first mass, opposite the second one. </summary>
    /// <param name="mass1"> Mass of the first, the larger body. </param>
    /// <param name="mass2"> Mass of the second body. </param>
    /// <param name="distance"> Distance between the two masses. </param>
    public static (N X, N Y) L3<N>(N mass1, N mass2, N distance)
        where N : IFloatingPointIeee754<N>
    {
        N mu = MassRatio(mass1, mass2);
        N guess = -(N.One + N.CreateTruncating(5) * mu / N.CreateTruncating(12));
        return (distance * Collinear(mu, guess, -N.CreateTruncating(2), -mu), N.Zero);
    }

    /// <summary> L4, ahead of the second mass on its orbit, at the apex of the equilateral triangle on the two masses. </summary>
    /// <param name="mass1"> Mass of the first, the larger body. </param>
    /// <param name="mass2"> Mass of the second body. </param>
    /// <param name="distance"> Distance between the two masses. </param>
    public static (N X, N Y) L4<N>(N mass1, N mass2, N distance)
        where N : IRootFunctions<N>
    {
        N mu = MassRatio(mass1, mass2);
        return (distance * (N.One / N.CreateTruncating(2) - mu), distance * N.Sqrt(N.CreateTruncating(3)) / N.CreateTruncating(2));
    }

    /// <summary> L5, behind the second mass on its orbit, the mirror image of <see cref="L4{N}"/>. </summary>
    /// <param name="mass1"> Mass of the first, the larger body. </param>
    /// <param name="mass2"> Mass of the second body. </param>
    /// <param name="distance"> Distance between the two masses. </param>
    public static (N X, N Y) L5<N>(N mass1, N mass2, N distance)
        where N : IRootFunctions<N>
    {
        var (x, y) = L4(mass1, mass2, distance);
        return (x, -y);
    }

    // share of the second mass in the whole, which places the first mass at -mu and the second at 1 - mu in units of the distance
    private static N MassRatio<N>(N mass1, N mass2)
        where N : INumberBase<N>
        => Barycenter.FromMasses(mass1, mass2, N.One);

    // radius of the Hill sphere of the second mass in units of the distance, about where L1 and L2 lie from it
    private static N Hill<N>(N mass1, N mass2)
        where N : IRootFunctions<N>
        => HillSphere.FromMasses(mass2, mass1 + mass2, N.One);

    /// <summary>
    /// Root of the balance along the line of the masses, in units of their distance, between the bounds where it goes
    /// from below zero to above: Newton's method from the guess, kept within the bounds by halving them.
    /// </summary>
    private static N Collinear<N>(N mu, N guess, N low, N high)
        where N : IFloatingPointIeee754<N>
    {
        // a guess on a bound sits on a mass when the second one has none, where the balance is 0 / 0
        N x = Inside(guess, low, high);
        for (int i = 0; i < 200; i++)
        {
            N toFirst = x + mu;
            N toSecond = x - N.One + mu;
            N cubeFirst = N.Abs(toFirst * toFirst * toFirst);
            N cubeSecond = N.Abs(toSecond * toSecond * toSecond);
            N balance = x - (N.One - mu) * toFirst / cubeFirst - mu * toSecond / cubeSecond;
            if (N.IsZero(balance))
            {
                return x;
            }

            if (N.IsNegative(balance))
            {
                low = x;
            }
            else
            {
                high = x;
            }

            N slope = N.One + N.CreateTruncating(2) * ((N.One - mu) / cubeFirst + mu / cubeSecond);
            N next = Inside(x - balance / slope, low, high);

            // within a unit of the last place Newton's method may step back and forth for good
            if (N.Abs(next - x) <= N.BitIncrement(N.Abs(x)) - N.Abs(x))
            {
                return next;
            }

            x = next;
        }

        return x;

        // the value when strictly within the bounds, else halfway between them; NaN falls to halfway too
        static N Inside(N value, N low, N high)
            => value > low && value < high ? value : (low + high) / N.CreateTruncating(2);
    }
}
