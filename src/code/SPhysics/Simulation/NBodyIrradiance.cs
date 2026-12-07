using System.Numerics;
using System.Runtime.InteropServices;

namespace SPhysics.Simulation;

/// <summary> Irradiance of bodies lit by one another, by the inverse-square law and superposition. </summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Inverse-square_law">wikipedia</a>
/// <para>
/// Every body is a point source that shines evenly in all directions and the bodies do not shade each other:
/// E_i = sum of I_j / r_ij^2 over the other bodies, where the radiant intensity I = P / (4 pi) of a source of power P.
/// </para>
/// </remarks>
public static class NBodyIrradiance
{
    /// <summary> Kernels over bodies whose components are stored in separate spans (structure of arrays), vectorized across the sources. </summary>
    /// <remarks>
    /// They write the targets only, so a caller can run separate ranges on separate threads; the result does not depend on how
    /// the bodies are split into ranges. The sum is split into the lanes of a vector, so the rounding depends on the vector
    /// width of the machine. A number type without hardware vectors runs the same kernel in scalar code.
    /// </remarks>
    public static class Soa
    {
        /// <summary> Computes the irradiance of the bodies in <paramref name="targets"/> from all other bodies in 2D. </summary>
        /// <typeparam name="N"> Number type. </typeparam>
        /// <param name="x"> X components of the positions. </param>
        /// <param name="y"> Y components of the positions. </param>
        /// <param name="intensities"> Radiant intensity of every body. </param>
        /// <param name="targets"> Bodies whose irradiance is computed. </param>
        /// <param name="irradiances"> Output buffer, of every body; a source at the position of a target adds nothing to it. </param>
        /// <exception cref="ArgumentException"> A span differs in length from <paramref name="x"/>. </exception>
        /// <exception cref="ArgumentOutOfRangeException"> <paramref name="targets"/> reaches outside the bodies. </exception>
        public static void ComputeIrradiances<N>(
            ReadOnlySpan<N> x, ReadOnlySpan<N> y,
            ReadOnlySpan<N> intensities, Range targets, Span<N> irradiances)
            where N : IFloatingPoint<N>
            => Kernel(x, y, default, intensities, targets, irradiances, spatial: false);

        /// <summary> Computes the irradiance of the bodies in <paramref name="targets"/> from all other bodies in 3D. </summary>
        /// <typeparam name="N"> Number type. </typeparam>
        /// <param name="x"> X components of the positions. </param>
        /// <param name="y"> Y components of the positions. </param>
        /// <param name="z"> Z components of the positions. </param>
        /// <param name="intensities"> Radiant intensity of every body. </param>
        /// <param name="targets"> Bodies whose irradiance is computed. </param>
        /// <param name="irradiances"> Output buffer, of every body; a source at the position of a target adds nothing to it. </param>
        /// <exception cref="ArgumentException"> A span differs in length from <paramref name="x"/>. </exception>
        /// <exception cref="ArgumentOutOfRangeException"> <paramref name="targets"/> reaches outside the bodies. </exception>
        public static void ComputeIrradiances<N>(
            ReadOnlySpan<N> x, ReadOnlySpan<N> y, ReadOnlySpan<N> z,
            ReadOnlySpan<N> intensities, Range targets, Span<N> irradiances)
            where N : IFloatingPoint<N>
            => Kernel(x, y, z, intensities, targets, irradiances, spatial: true);
    }

    // z is read only when spatial
    private static void Kernel<N>(
        ReadOnlySpan<N> x, ReadOnlySpan<N> y, ReadOnlySpan<N> z,
        ReadOnlySpan<N> intensities, Range targets, Span<N> irradiances,
        bool spatial)
        where N : IFloatingPoint<N>
    {
        SystemSpans.RequireLengths(x.Length, y.Length, intensities.Length, irradiances.Length);
        if (spatial)
            SystemSpans.RequireLengths(x.Length, z.Length);

        int n = x.Length;
        var (first, count) = targets.GetOffsetAndLength(n);
        bool vectorized = Vector.IsHardwareAccelerated && Vector<N>.IsSupported;

        for (int i = first; i < first + count; i++)
        {
            N xi = x[i];
            N yi = y[i];
            N zi = spatial ? z[i] : N.Zero;
            int j = 0;
            var sum = N.Zero;

            if (vectorized && n >= Vector<N>.Count)
            {
                int width = Vector<N>.Count;
                ref N x0 = ref MemoryMarshal.GetReference(x);
                ref N y0 = ref MemoryMarshal.GetReference(y);
                ref N z0 = ref MemoryMarshal.GetReference(z);
                ref N i0 = ref MemoryMarshal.GetReference(intensities);
                var vxi = new Vector<N>(xi);
                var vyi = new Vector<N>(yi);
                var vzi = new Vector<N>(zi);
                var vsum = Vector<N>.Zero;

                for (; j + width <= n; j += width)
                {
                    nuint at = (nuint)j;
                    var rx = Vector.LoadUnsafe(ref x0, at) - vxi;
                    var ry = Vector.LoadUnsafe(ref y0, at) - vyi;
                    var r2 = rx * rx + ry * ry;
                    if (spatial)
                    {
                        var rz = Vector.LoadUnsafe(ref z0, at) - vzi;
                        r2 += rz * rz;
                    }

                    // the lane of the target itself divides by zero and is dropped here
                    vsum += Vector.ConditionalSelect(
                        Vector.Equals(r2, Vector<N>.Zero), Vector<N>.Zero, Vector.LoadUnsafe(ref i0, at) / r2);
                }

                sum = Vector.Sum(vsum);
            }

            for (; j < n; j++)
            {
                N rx = x[j] - xi;
                N ry = y[j] - yi;
                N rz = spatial ? z[j] - zi : N.Zero;
                N r2 = rx * rx + ry * ry + rz * rz;
                if (!N.IsZero(r2))
                    sum += intensities[j] / r2;
            }

            irradiances[i] = sum;
        }
    }
}
