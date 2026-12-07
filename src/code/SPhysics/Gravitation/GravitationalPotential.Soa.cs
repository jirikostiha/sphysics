using System.Numerics;
using System.Runtime.InteropServices;
using SPhysics.Simulation;

namespace SPhysics.Gravitation;

public static partial class GravitationalPotential
{
    /// <summary> Kernels over sources whose components are stored in separate spans (structure of arrays), vectorized across them. </summary>
    /// <remarks>
    /// The terms are split into the lanes of a vector, so the rounding depends on the vector width of the machine.
    /// A number type without hardware vectors runs in scalar code.
    /// </remarks>
    public static class Soa
    {
        /// <summary> Softened potential of all point masses at a point in 2D. </summary>
        /// <remarks>
        /// The sum of <see cref="GravitationalPotential.Softened{N}"/> over the masses, the potential of the accelerations
        /// <see cref="NBodyGravity"/> computes. A caller leaves masses out by summing the slices around them.
        /// </remarks>
        /// <typeparam name="N"> Number type. </typeparam>
        /// <param name="at"> Point of the potential. </param>
        /// <param name="x"> X components of the positions of the masses. </param>
        /// <param name="y"> Y components of the positions of the masses. </param>
        /// <param name="masses"> Point masses. </param>
        /// <param name="softening"> Softening length; the effective squared distance is r^2 + softening^2. </param>
        /// <param name="gravitationalConstant"> Gravitational constant. </param>
        /// <exception cref="ArgumentException"> A span differs in length from <paramref name="x"/>. </exception>
        public static N Softened<N>(
            (N X, N Y) at, ReadOnlySpan<N> x, ReadOnlySpan<N> y,
            ReadOnlySpan<N> masses, N softening, N gravitationalConstant)
            where N : IRootFunctions<N>
            => Kernel((at.X, at.Y, N.Zero), x, y, default, masses, softening, gravitationalConstant, spatial: false);

        /// <summary> Softened potential of all point masses at a point in 3D. </summary>
        /// <remarks> As the 2D overload. </remarks>
        /// <typeparam name="N"> Number type. </typeparam>
        /// <param name="at"> Point of the potential. </param>
        /// <param name="x"> X components of the positions of the masses. </param>
        /// <param name="y"> Y components of the positions of the masses. </param>
        /// <param name="z"> Z components of the positions of the masses. </param>
        /// <param name="masses"> Point masses. </param>
        /// <param name="softening"> Softening length; the effective squared distance is r^2 + softening^2. </param>
        /// <param name="gravitationalConstant"> Gravitational constant. </param>
        /// <exception cref="ArgumentException"> A span differs in length from <paramref name="x"/>. </exception>
        public static N Softened<N>(
            (N X, N Y, N Z) at, ReadOnlySpan<N> x, ReadOnlySpan<N> y, ReadOnlySpan<N> z,
            ReadOnlySpan<N> masses, N softening, N gravitationalConstant)
            where N : IRootFunctions<N>
            => Kernel(at, x, y, z, masses, softening, gravitationalConstant, spatial: true);
    }

    // z is read only when spatial
    private static N Kernel<N>(
        (N X, N Y, N Z) at, ReadOnlySpan<N> x, ReadOnlySpan<N> y, ReadOnlySpan<N> z,
        ReadOnlySpan<N> masses, N softening, N gravitationalConstant,
        bool spatial)
        where N : IRootFunctions<N>
    {
        SystemSpans.RequireLengths(x.Length, y.Length, masses.Length);
        if (spatial)
            SystemSpans.RequireLengths(x.Length, z.Length);

        int n = x.Length;
        int j = 0;
        var potential = N.Zero;

        if (Vector.IsHardwareAccelerated && Vector<N>.IsSupported && n >= Vector<N>.Count)
        {
            int width = Vector<N>.Count;
            ref N x0 = ref MemoryMarshal.GetReference(x);
            ref N y0 = ref MemoryMarshal.GetReference(y);
            ref N z0 = ref MemoryMarshal.GetReference(z);
            ref N m0 = ref MemoryMarshal.GetReference(masses);
            var xi = new Vector<N>(at.X);
            var yi = new Vector<N>(at.Y);
            var zi = new Vector<N>(at.Z);
            var vSoft2 = new Vector<N>(softening * softening);
            var sum = Vector<N>.Zero;

            // separate loops, the 2D one skips the z lanes
            if (spatial)
            {
                for (; j + width <= n; j += width)
                {
                    nuint index = (nuint)j;
                    var rx = Vector.LoadUnsafe(ref x0, index) - xi;
                    var ry = Vector.LoadUnsafe(ref y0, index) - yi;
                    var rz = Vector.LoadUnsafe(ref z0, index) - zi;
                    sum += Vector.LoadUnsafe(ref m0, index) / Vector.SquareRoot(rx * rx + ry * ry + rz * rz + vSoft2);
                }
            }
            else
            {
                for (; j + width <= n; j += width)
                {
                    nuint index = (nuint)j;
                    var rx = Vector.LoadUnsafe(ref x0, index) - xi;
                    var ry = Vector.LoadUnsafe(ref y0, index) - yi;
                    sum += Vector.LoadUnsafe(ref m0, index) / Vector.SquareRoot(rx * rx + ry * ry + vSoft2);
                }
            }

            potential = -gravitationalConstant * Vector.Sum(sum);
        }

        for (; j < n; j++)
        {
            N rx = x[j] - at.X;
            N ry = y[j] - at.Y;
            N rz = spatial ? z[j] - at.Z : N.Zero;
            potential += Softened(masses[j], rx * rx + ry * ry + rz * rz, softening, gravitationalConstant);
        }

        return potential;
    }
}
