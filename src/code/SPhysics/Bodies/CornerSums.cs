using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics;

/// <summary>
/// Terms of the closed forms of the gravity of a box and a plate, which are summed over their corners, and the multipole
/// expansion that replaces them far away.
/// </summary>
/// <remarks>
/// u, v and w are the offsets of a corner from the point the gravity is taken at, and r the distance between them.
/// A term whose factor is zero is zero, though its logarithm or arctangent may be undefined there: on an edge or a
/// face, the limit of the term is zero.
/// </remarks>
internal static class CornerSums
{
    /// <summary> Sign of the corner (i, j, k) in the sum: plus at the far end of an odd number of edges. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Sign<N>(int ends)
        where N : INumberBase<N>
        => ends % 2 == 1 ? N.One : -N.One;

    /// <summary> Offset of the near (0) or the far (1) end of an edge of the length, centred on zero, from the coordinate. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Offset<N>(int end, N length, N coordinate)
        where N : IFloatingPointIeee754<N>
        => (end == 0 ? -length : length) / N.CreateTruncating(2) - coordinate;

    /// <summary> ln(w + r), where rest = r^2 - w^2; a negative w takes ln(rest / (r - w)), which does not cancel. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N LogOfSum<N>(N w, N r, N rest)
        where N : IFloatingPointIeee754<N>
        => N.IsNegative(w) ? N.Log(rest / (r - w)) : N.Log(w + r);

    /// <summary> factor * term, zero when the factor is. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Times<N>(N factor, N term)
        where N : IFloatingPointIeee754<N>
        => N.IsZero(factor) ? N.Zero : factor * term;

    /// <summary> factor * ln(w + r), zero when the factor is. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N TimesLog<N>(N factor, N w, N r, N rest)
        where N : IFloatingPointIeee754<N>
        => Times(factor, LogOfSum(w, r, rest));

    /// <summary> factor * atan(numerator / (denominator * r)), zero when the factor is. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N TimesAtan<N>(N factor, N numerator, N denominator, N r)
        where N : IFloatingPointIeee754<N>
        => Times(factor, N.Atan(numerator / (denominator * r)));

    /// <summary>
    /// Whether the point at the squared distance from the centre lies so far that <see cref="FarIntensity"/> takes over:
    /// there the expansion and the closed form agree best, as the terms of the corners cancel to more digits farther away
    /// and the expansion leaves less out. The fewer digits the number has, the nearer it is: about fifty diagonals of the
    /// box for a double, four for a float.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsFar<N>(N distanceSquared, N diagonalSquared)
        where N : IFloatingPointIeee754<N>
    {
        N ratio = distanceSquared / diagonalSquared;
        N precision = N.BitIncrement(N.One) - N.One;

        // 2500^4 * 2^-52, the value of a double at fifty diagonals
        return ratio * ratio * ratio * ratio * precision > N.CreateTruncating(0.008673617379884035);
    }

    /// <summary>
    /// Intensity of a point mass with the quadrupole moments q per unit of its mass along the axes, the first terms of the
    /// multipole expansion of a body symmetric to the planes through its centre:
    /// <c>-G m p / r^3 + G m q_k p_k / r^5 - 5/2 G m S p / r^7</c>, where <c>S = sum q_k p_k^2</c>. The terms of odd order
    /// vanish by the symmetry, so the next one is smaller than the first by the fourth power of the size over the distance.
    /// </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Multipole_expansion">wikipedia</a></remarks>
    public static (N X, N Y, N Z) FarIntensity<N>(N mass, (N X, N Y, N Z) q, (N X, N Y, N Z) p, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        N r2 = p.X * p.X + p.Y * p.Y + p.Z * p.Z;
        N r = N.Sqrt(r2);
        (N X, N Y, N Z) unit = (p.X / r, p.Y / r, p.Z / r);
        N s = (q.X * unit.X * unit.X + q.Y * unit.Y * unit.Y + q.Z * unit.Z * unit.Z) / r2;
        N common = N.One + N.CreateTruncating(2.5) * s;
        N scale = -gravitationalConstant * mass / r2;
        return (scale * (common - q.X / r2) * unit.X, scale * (common - q.Y / r2) * unit.Y, scale * (common - q.Z / r2) * unit.Z);
    }

    /// <summary> Potential of the expansion of <see cref="FarIntensity"/>, <c>-G m / r - G m S / (2 r^5)</c>. </summary>
    public static N FarPotential<N>(N mass, (N X, N Y, N Z) q, (N X, N Y, N Z) p, N gravitationalConstant)
        where N : IFloatingPointIeee754<N>
    {
        N r2 = p.X * p.X + p.Y * p.Y + p.Z * p.Z;
        N r = N.Sqrt(r2);
        (N X, N Y, N Z) unit = (p.X / r, p.Y / r, p.Z / r);
        N s = (q.X * unit.X * unit.X + q.Y * unit.Y * unit.Y + q.Z * unit.Z * unit.Z) / r2;
        return -gravitationalConstant * mass / r * (N.One + s / N.CreateTruncating(2));
    }

    /// <summary> Quadrupole moments of a uniform box or plate along its edges per unit of its mass, <c>(2 a^2 - b^2 - c^2) / 12</c> and its turns; a plate has c = 0. </summary>
    public static (N X, N Y, N Z) Quadrupole<N>(N a, N b, N c)
        where N : IFloatingPointIeee754<N>
    {
        var (a2, b2, c2) = (a * a, b * b, c * c);
        N twelve = N.CreateTruncating(12);
        return ((a2 + a2 - b2 - c2) / twelve, (b2 + b2 - a2 - c2) / twelve, (c2 + c2 - a2 - b2) / twelve);
    }

    /// <summary>
    /// ln(v1 + r1) - ln(v0 + r0) along an edge at the offset u, from v0 to v1 > v0. Where the whole edge lies behind the
    /// point, both logarithms take ln(u^2) - ln(r - v), and the ln(u^2), infinite on the line of the edge, cancels.
    /// </summary>
    public static N LogDifference<N>(N u, N v0, N v1)
        where N : IFloatingPointIeee754<N>
    {
        N u2 = u * u;
        N r0 = N.Sqrt(u2 + v0 * v0);
        N r1 = N.Sqrt(u2 + v1 * v1);
        return N.IsPositive(v1) && !N.IsZero(v1)
            ? N.Log(v1 + r1) - LogOfSum(v0, r0, u2)
            : N.Log(r0 - v0) - N.Log(r1 - v1);
    }
}
