using System.Buffers;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SPhysics.Simulation;

public static partial class NBodyGravity
{
    /// <summary>
    /// Adds to the accelerations of the bodies in 2D the pull of fixed point masses, sources the bodies do not pull
    /// back (O(n * sources)), a gravitational constant per body.
    /// </summary>
    /// <remarks>
    /// The sources stay where they are, as a mass held in place does, so they exchange no momentum with the bodies.
    /// The accelerations are added to, not overwritten, so the pull of the sources joins the pull of the bodies on
    /// each other the other overloads compute. A source at the place of a body pulls it by nothing without softening,
    /// as the direction is undefined there. The components are copied into spans and run the kernel of
    /// <see cref="Soa"/>.
    /// </remarks>
    /// <typeparam name="N"> Number type. </typeparam>
    /// <param name="positions"> Body positions. </param>
    /// <param name="gravitationalConstants"> Per-body gravitational constant (length must equal <paramref name="positions"/>). </param>
    /// <param name="sourcePositions"> Positions of the fixed masses. </param>
    /// <param name="sourceMasses"> Fixed masses (length must equal <paramref name="sourcePositions"/>). </param>
    /// <param name="softening"> Softening length; the effective squared distance is r^2 + softening^2. </param>
    /// <param name="cutoff">
    /// Farthest distance at which a source still pulls a body; positive infinity skips none. A numerical cutoff, not a
    /// law of physics: see the remarks of <see cref="NBodyGravity"/>.
    /// </param>
    /// <param name="accelerations"> Buffer the pull is added to (length must equal <paramref name="positions"/>). </param>
    /// <exception cref="ArgumentException"> A span differs in length from its counterpart. </exception>
    /// <exception cref="ArgumentOutOfRangeException"> <paramref name="cutoff"/> is negative or NaN. </exception>
    public static void AddAccelerationsFromSources<N>(
        ReadOnlySpan<(N X, N Y)> positions,
        ReadOnlySpan<N> gravitationalConstants,
        ReadOnlySpan<(N X, N Y)> sourcePositions,
        ReadOnlySpan<N> sourceMasses,
        N softening,
        N cutoff,
        Span<(N X, N Y)> accelerations)
        where N : IRootFunctions<N>
    {
        SystemSpans.RequireLengths(positions.Length, gravitationalConstants.Length, accelerations.Length);
        SystemSpans.RequireLengths(sourcePositions.Length, sourceMasses.Length);
        var reach = Cutoff<N>.Of(cutoff);

        // one pooled buffer: x, y, the accelerations of the two, then x and y of the sources
        int n = positions.Length;
        int k = sourcePositions.Length;
        N[] buffer = ArrayPool<N>.Shared.Rent((4 * n) + (2 * k));
        try
        {
            var x = buffer.AsSpan(0, n);
            var y = buffer.AsSpan(n, n);
            var ax = buffer.AsSpan(2 * n, n);
            var ay = buffer.AsSpan(3 * n, n);
            var sourceX = buffer.AsSpan(4 * n, k);
            var sourceY = buffer.AsSpan((4 * n) + k, k);
            for (int i = 0; i < n; i++)
            {
                (x[i], y[i]) = positions[i];
                (ax[i], ay[i]) = accelerations[i];
            }

            for (int s = 0; s < k; s++)
                (sourceX[s], sourceY[s]) = sourcePositions[s];

            SourcesKernel<N>(x, y, default, gravitationalConstants, sourceX, sourceY, default, sourceMasses, softening, reach, ax, ay, default, spatial: false);

            for (int i = 0; i < n; i++)
                accelerations[i] = (ax[i], ay[i]);
        }
        finally
        {
            ArrayPool<N>.Shared.Return(buffer, RuntimeHelpers.IsReferenceOrContainsReferences<N>());
        }
    }

    /// <summary>
    /// Adds to the accelerations of the bodies in 3D the pull of fixed point masses, sources the bodies do not pull
    /// back (O(n * sources)), a gravitational constant per body.
    /// </summary>
    /// <remarks> See the 2D overload. </remarks>
    /// <typeparam name="N"> Number type. </typeparam>
    /// <param name="positions"> Body positions. </param>
    /// <param name="gravitationalConstants"> Per-body gravitational constant (length must equal <paramref name="positions"/>). </param>
    /// <param name="sourcePositions"> Positions of the fixed masses. </param>
    /// <param name="sourceMasses"> Fixed masses (length must equal <paramref name="sourcePositions"/>). </param>
    /// <param name="softening"> Softening length; the effective squared distance is r^2 + softening^2. </param>
    /// <param name="cutoff">
    /// Farthest distance at which a source still pulls a body; positive infinity skips none. A numerical cutoff, not a
    /// law of physics: see the remarks of <see cref="NBodyGravity"/>.
    /// </param>
    /// <param name="accelerations"> Buffer the pull is added to (length must equal <paramref name="positions"/>). </param>
    /// <exception cref="ArgumentException"> A span differs in length from its counterpart. </exception>
    /// <exception cref="ArgumentOutOfRangeException"> <paramref name="cutoff"/> is negative or NaN. </exception>
    public static void AddAccelerationsFromSources<N>(
        ReadOnlySpan<(N X, N Y, N Z)> positions,
        ReadOnlySpan<N> gravitationalConstants,
        ReadOnlySpan<(N X, N Y, N Z)> sourcePositions,
        ReadOnlySpan<N> sourceMasses,
        N softening,
        N cutoff,
        Span<(N X, N Y, N Z)> accelerations)
        where N : IRootFunctions<N>
    {
        SystemSpans.RequireLengths(positions.Length, gravitationalConstants.Length, accelerations.Length);
        SystemSpans.RequireLengths(sourcePositions.Length, sourceMasses.Length);
        var reach = Cutoff<N>.Of(cutoff);

        // one pooled buffer: x, y, z, the accelerations of the three, then x, y and z of the sources
        int n = positions.Length;
        int k = sourcePositions.Length;
        N[] buffer = ArrayPool<N>.Shared.Rent((6 * n) + (3 * k));
        try
        {
            var x = buffer.AsSpan(0, n);
            var y = buffer.AsSpan(n, n);
            var z = buffer.AsSpan(2 * n, n);
            var ax = buffer.AsSpan(3 * n, n);
            var ay = buffer.AsSpan(4 * n, n);
            var az = buffer.AsSpan(5 * n, n);
            var sourceX = buffer.AsSpan(6 * n, k);
            var sourceY = buffer.AsSpan((6 * n) + k, k);
            var sourceZ = buffer.AsSpan((6 * n) + (2 * k), k);
            for (int i = 0; i < n; i++)
            {
                (x[i], y[i], z[i]) = positions[i];
                (ax[i], ay[i], az[i]) = accelerations[i];
            }

            for (int s = 0; s < k; s++)
                (sourceX[s], sourceY[s], sourceZ[s]) = sourcePositions[s];

            SourcesKernel<N>(x, y, z, gravitationalConstants, sourceX, sourceY, sourceZ, sourceMasses, softening, reach, ax, ay, az, spatial: true);

            for (int i = 0; i < n; i++)
                accelerations[i] = (ax[i], ay[i], az[i]);
        }
        finally
        {
            ArrayPool<N>.Shared.Return(buffer, RuntimeHelpers.IsReferenceOrContainsReferences<N>());
        }
    }

    public static partial class Soa
    {
        /// <summary>
        /// Adds to the accelerations of the bodies in 2D the pull of fixed point masses, sources the bodies do not pull
        /// back (O(n * sources)), a gravitational constant per body, vectorized across the bodies.
        /// </summary>
        /// <remarks>
        /// See the overload of <see cref="NBodyGravity"/> over tuples. A lane of a vector is a body, which sums the pulls
        /// of the sources in their order, as the scalar code does, so the results do not depend on the vector width.
        /// </remarks>
        /// <typeparam name="N"> Number type. </typeparam>
        /// <param name="x"> X components of the body positions. </param>
        /// <param name="y"> Y components of the body positions. </param>
        /// <param name="gravitationalConstants"> Per-body gravitational constant. </param>
        /// <param name="sourceX"> X components of the positions of the fixed masses. </param>
        /// <param name="sourceY"> Y components of the positions of the fixed masses. </param>
        /// <param name="sourceMasses"> Fixed masses. </param>
        /// <param name="softening"> Softening length; the effective squared distance is r^2 + softening^2. </param>
        /// <param name="cutoff">
        /// Farthest distance at which a source still pulls a body; positive infinity skips none. A numerical cutoff, not a
        /// law of physics: see the remarks of <see cref="NBodyGravity"/>.
        /// </param>
        /// <param name="accelerationsX"> Buffer the x components of the pull are added to. </param>
        /// <param name="accelerationsY"> Buffer the y components of the pull are added to. </param>
        /// <exception cref="ArgumentException"> A span differs in length from its counterpart. </exception>
        /// <exception cref="ArgumentOutOfRangeException"> <paramref name="cutoff"/> is negative or NaN. </exception>
        public static void AddAccelerationsFromSources<N>(
            ReadOnlySpan<N> x, ReadOnlySpan<N> y, ReadOnlySpan<N> gravitationalConstants,
            ReadOnlySpan<N> sourceX, ReadOnlySpan<N> sourceY, ReadOnlySpan<N> sourceMasses,
            N softening, N cutoff,
            Span<N> accelerationsX, Span<N> accelerationsY)
            where N : IRootFunctions<N>
            => SourcesKernel(x, y, default, gravitationalConstants, sourceX, sourceY, default, sourceMasses, softening, Cutoff<N>.Of(cutoff), accelerationsX, accelerationsY, default, spatial: false);

        /// <summary>
        /// Adds to the accelerations of the bodies in 3D the pull of fixed point masses, sources the bodies do not pull
        /// back (O(n * sources)), a gravitational constant per body, vectorized across the bodies.
        /// </summary>
        /// <remarks> See the 2D overload. </remarks>
        /// <typeparam name="N"> Number type. </typeparam>
        /// <param name="x"> X components of the body positions. </param>
        /// <param name="y"> Y components of the body positions. </param>
        /// <param name="z"> Z components of the body positions. </param>
        /// <param name="gravitationalConstants"> Per-body gravitational constant. </param>
        /// <param name="sourceX"> X components of the positions of the fixed masses. </param>
        /// <param name="sourceY"> Y components of the positions of the fixed masses. </param>
        /// <param name="sourceZ"> Z components of the positions of the fixed masses. </param>
        /// <param name="sourceMasses"> Fixed masses. </param>
        /// <param name="softening"> Softening length; the effective squared distance is r^2 + softening^2. </param>
        /// <param name="cutoff">
        /// Farthest distance at which a source still pulls a body; positive infinity skips none. A numerical cutoff, not a
        /// law of physics: see the remarks of <see cref="NBodyGravity"/>.
        /// </param>
        /// <param name="accelerationsX"> Buffer the x components of the pull are added to. </param>
        /// <param name="accelerationsY"> Buffer the y components of the pull are added to. </param>
        /// <param name="accelerationsZ"> Buffer the z components of the pull are added to. </param>
        /// <exception cref="ArgumentException"> A span differs in length from its counterpart. </exception>
        /// <exception cref="ArgumentOutOfRangeException"> <paramref name="cutoff"/> is negative or NaN. </exception>
        public static void AddAccelerationsFromSources<N>(
            ReadOnlySpan<N> x, ReadOnlySpan<N> y, ReadOnlySpan<N> z, ReadOnlySpan<N> gravitationalConstants,
            ReadOnlySpan<N> sourceX, ReadOnlySpan<N> sourceY, ReadOnlySpan<N> sourceZ, ReadOnlySpan<N> sourceMasses,
            N softening, N cutoff,
            Span<N> accelerationsX, Span<N> accelerationsY, Span<N> accelerationsZ)
            where N : IRootFunctions<N>
            => SourcesKernel(x, y, z, gravitationalConstants, sourceX, sourceY, sourceZ, sourceMasses, softening, Cutoff<N>.Of(cutoff), accelerationsX, accelerationsY, accelerationsZ, spatial: true);
    }

    public static partial class Scalar
    {
        /// <summary>
        /// Adds to the accelerations of the bodies in 2D the pull of fixed point masses, sources the bodies do not pull
        /// back (O(n * sources)), a gravitational constant per body, in scalar code without copies.
        /// </summary>
        /// <remarks>
        /// See the overload of <see cref="NBodyGravity"/> over tuples, which gives the same results to the last bit: a
        /// lane of its vectors sums the pulls of the sources in the same operations and order. This one is faster for a
        /// few bodies, where copying the components costs more than the vectors save; slower for many bodies.
        /// </remarks>
        /// <typeparam name="N"> Number type. </typeparam>
        /// <param name="positions"> Body positions. </param>
        /// <param name="gravitationalConstants"> Per-body gravitational constant (length must equal <paramref name="positions"/>). </param>
        /// <param name="sourcePositions"> Positions of the fixed masses. </param>
        /// <param name="sourceMasses"> Fixed masses (length must equal <paramref name="sourcePositions"/>). </param>
        /// <param name="softening"> Softening length; the effective squared distance is r^2 + softening^2. </param>
        /// <param name="cutoff">
        /// Farthest distance at which a source still pulls a body; positive infinity skips none. A numerical cutoff, not a
        /// law of physics: see the remarks of <see cref="NBodyGravity"/>.
        /// </param>
        /// <param name="accelerations"> Buffer the pull is added to (length must equal <paramref name="positions"/>). </param>
        /// <exception cref="ArgumentException"> A span differs in length from its counterpart. </exception>
        /// <exception cref="ArgumentOutOfRangeException"> <paramref name="cutoff"/> is negative or NaN. </exception>
        public static void AddAccelerationsFromSources<N>(
            ReadOnlySpan<(N X, N Y)> positions,
            ReadOnlySpan<N> gravitationalConstants,
            ReadOnlySpan<(N X, N Y)> sourcePositions,
            ReadOnlySpan<N> sourceMasses,
            N softening,
            N cutoff,
            Span<(N X, N Y)> accelerations)
            where N : IRootFunctions<N>
        {
            SystemSpans.RequireLengths(positions.Length, gravitationalConstants.Length, accelerations.Length);
            SystemSpans.RequireLengths(sourcePositions.Length, sourceMasses.Length);
            var reach = Cutoff<N>.Of(cutoff);
            N soft2 = softening * softening;

            for (int i = 0; i < positions.Length; i++)
            {
                var (px, py) = positions[i];
                N g = gravitationalConstants[i];
                var (sumX, sumY) = accelerations[i];
                for (int s = 0; s < sourcePositions.Length; s++)
                {
                    N rx = sourcePositions[s].X - px;
                    N ry = sourcePositions[s].Y - py;
                    N k = SourceFactor(rx * rx + ry * ry, g, sourceMasses[s], soft2, reach);
                    sumX += rx * k;
                    sumY += ry * k;
                }

                accelerations[i] = (sumX, sumY);
            }
        }

        /// <summary>
        /// Adds to the accelerations of the bodies in 3D the pull of fixed point masses, sources the bodies do not pull
        /// back (O(n * sources)), a gravitational constant per body, in scalar code without copies.
        /// </summary>
        /// <remarks> See the 2D overload. </remarks>
        /// <typeparam name="N"> Number type. </typeparam>
        /// <param name="positions"> Body positions. </param>
        /// <param name="gravitationalConstants"> Per-body gravitational constant (length must equal <paramref name="positions"/>). </param>
        /// <param name="sourcePositions"> Positions of the fixed masses. </param>
        /// <param name="sourceMasses"> Fixed masses (length must equal <paramref name="sourcePositions"/>). </param>
        /// <param name="softening"> Softening length; the effective squared distance is r^2 + softening^2. </param>
        /// <param name="cutoff">
        /// Farthest distance at which a source still pulls a body; positive infinity skips none. A numerical cutoff, not a
        /// law of physics: see the remarks of <see cref="NBodyGravity"/>.
        /// </param>
        /// <param name="accelerations"> Buffer the pull is added to (length must equal <paramref name="positions"/>). </param>
        /// <exception cref="ArgumentException"> A span differs in length from its counterpart. </exception>
        /// <exception cref="ArgumentOutOfRangeException"> <paramref name="cutoff"/> is negative or NaN. </exception>
        public static void AddAccelerationsFromSources<N>(
            ReadOnlySpan<(N X, N Y, N Z)> positions,
            ReadOnlySpan<N> gravitationalConstants,
            ReadOnlySpan<(N X, N Y, N Z)> sourcePositions,
            ReadOnlySpan<N> sourceMasses,
            N softening,
            N cutoff,
            Span<(N X, N Y, N Z)> accelerations)
            where N : IRootFunctions<N>
        {
            SystemSpans.RequireLengths(positions.Length, gravitationalConstants.Length, accelerations.Length);
            SystemSpans.RequireLengths(sourcePositions.Length, sourceMasses.Length);
            var reach = Cutoff<N>.Of(cutoff);
            N soft2 = softening * softening;

            for (int i = 0; i < positions.Length; i++)
            {
                var (px, py, pz) = positions[i];
                N g = gravitationalConstants[i];
                var (sumX, sumY, sumZ) = accelerations[i];
                for (int s = 0; s < sourcePositions.Length; s++)
                {
                    N rx = sourcePositions[s].X - px;
                    N ry = sourcePositions[s].Y - py;
                    N rz = sourcePositions[s].Z - pz;
                    N k = SourceFactor(rx * rx + ry * ry + rz * rz, g, sourceMasses[s], soft2, reach);
                    sumX += rx * k;
                    sumY += ry * k;
                    sumZ += rz * k;
                }

                accelerations[i] = (sumX, sumY, sumZ);
            }
        }
    }

    // g * m / r^3 of a body and a source at the squared distance r2, zero beyond the cutoff or on an unsoftened
    // source, where the direction is undefined; the operations and their order are those of a vector lane
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static N SourceFactor<N>(N r2, N g, N mass, N soft2, Cutoff<N> cutoff)
        where N : IRootFunctions<N>
    {
        N r2s = r2 + soft2;
        return cutoff.Skips(r2) || N.IsZero(r2s) ? N.Zero : g * mass * InverseCube(r2s);
    }

    // z, the z of the sources and az are read only when spatial
    private static void SourcesKernel<N>(
        ReadOnlySpan<N> x, ReadOnlySpan<N> y, ReadOnlySpan<N> z, ReadOnlySpan<N> gravitationalConstants,
        ReadOnlySpan<N> sourceX, ReadOnlySpan<N> sourceY, ReadOnlySpan<N> sourceZ, ReadOnlySpan<N> sourceMasses,
        N softening, Cutoff<N> cutoff,
        Span<N> ax, Span<N> ay, Span<N> az,
        bool spatial)
        where N : IRootFunctions<N>
    {
        SystemSpans.RequireLengths(x.Length, y.Length, gravitationalConstants.Length);
        SystemSpans.RequireLengths(x.Length, ax.Length, ay.Length);
        SystemSpans.RequireLengths(sourceMasses.Length, sourceX.Length, sourceY.Length);
        if (spatial)
        {
            SystemSpans.RequireLengths(x.Length, z.Length, az.Length);
            SystemSpans.RequireLengths(sourceMasses.Length, sourceZ.Length);
        }

        int n = x.Length;
        N soft2 = softening * softening;

        int i = 0;
        if (Vector.IsHardwareAccelerated && Vector<N>.IsSupported && n >= Vector<N>.Count)
            i = VectorSources(x, y, z, gravitationalConstants, sourceX, sourceY, sourceZ, sourceMasses, soft2, cutoff, ax, ay, az, spatial);

        // the bodies short of a whole vector, in the same operations and order as a lane
        for (; i < n; i++)
        {
            N g = gravitationalConstants[i];
            var (sumX, sumY, sumZ) = (ax[i], ay[i], spatial ? az[i] : N.Zero);
            for (int s = 0; s < sourceMasses.Length; s++)
            {
                N rx = sourceX[s] - x[i];
                N ry = sourceY[s] - y[i];
                N r2 = rx * rx + ry * ry;
                N rz = N.Zero;
                if (spatial)
                {
                    rz = sourceZ[s] - z[i];
                    r2 += rz * rz;
                }

                N k = SourceFactor(r2, g, sourceMasses[s], soft2, cutoff);
                sumX += rx * k;
                sumY += ry * k;
                sumZ += rz * k;
            }

            ax[i] = sumX;
            ay[i] = sumY;
            if (spatial)
                az[i] = sumZ;
        }
    }

    // the bodies in whole vectors, each pulled by every source; returns the first body left to the scalar loop.
    // The loads and stores stay within the spans, as i + width <= n.
    private static int VectorSources<N>(
        ReadOnlySpan<N> x, ReadOnlySpan<N> y, ReadOnlySpan<N> z, ReadOnlySpan<N> gravitationalConstants,
        ReadOnlySpan<N> sourceX, ReadOnlySpan<N> sourceY, ReadOnlySpan<N> sourceZ, ReadOnlySpan<N> sourceMasses,
        N soft2, Cutoff<N> cutoff,
        Span<N> ax, Span<N> ay, Span<N> az,
        bool spatial)
        where N : IRootFunctions<N>
    {
        int n = x.Length;
        int width = Vector<N>.Count;

        ref N x0 = ref MemoryMarshal.GetReference(x);
        ref N y0 = ref MemoryMarshal.GetReference(y);
        ref N z0 = ref MemoryMarshal.GetReference(z);
        ref N g0 = ref MemoryMarshal.GetReference(gravitationalConstants);
        ref N ax0 = ref MemoryMarshal.GetReference(ax);
        ref N ay0 = ref MemoryMarshal.GetReference(ay);
        ref N az0 = ref MemoryMarshal.GetReference(az);

        var vSoft2 = new Vector<N>(soft2);
        var vCutoff2 = new Vector<N>(cutoff.Squared);

        int i = 0;
        for (; i + width <= n; i += width)
        {
            nuint at = (nuint)i;
            var xi = Vector.LoadUnsafe(ref x0, at);
            var yi = Vector.LoadUnsafe(ref y0, at);
            var g = Vector.LoadUnsafe(ref g0, at);
            var sumX = Vector.LoadUnsafe(ref ax0, at);
            var sumY = Vector.LoadUnsafe(ref ay0, at);

            // separate loops, the 2D one skips the z lanes, as in the pair kernel
            if (spatial)
            {
                var zi = Vector.LoadUnsafe(ref z0, at);
                var sumZ = Vector.LoadUnsafe(ref az0, at);
                for (int s = 0; s < sourceMasses.Length; s++)
                {
                    var rx = new Vector<N>(sourceX[s]) - xi;
                    var ry = new Vector<N>(sourceY[s]) - yi;
                    var rz = new Vector<N>(sourceZ[s]) - zi;
                    var r2 = rx * rx + ry * ry;
                    r2 += rz * rz;
                    var k = g * new Vector<N>(sourceMasses[s]) * SourceInverseCube(r2, vSoft2, vCutoff2, cutoff.Limited);
                    sumX += rx * k;
                    sumY += ry * k;
                    sumZ += rz * k;
                }

                sumZ.StoreUnsafe(ref az0, at);
            }
            else
            {
                for (int s = 0; s < sourceMasses.Length; s++)
                {
                    var rx = new Vector<N>(sourceX[s]) - xi;
                    var ry = new Vector<N>(sourceY[s]) - yi;
                    var r2 = rx * rx + ry * ry;
                    var k = g * new Vector<N>(sourceMasses[s]) * SourceInverseCube(r2, vSoft2, vCutoff2, cutoff.Limited);
                    sumX += rx * k;
                    sumY += ry * k;
                }
            }

            sumX.StoreUnsafe(ref ax0, at);
            sumY.StoreUnsafe(ref ay0, at);
        }

        return i;
    }

    // 1 / r^3 from the softened squared distance, zero in a lane the scalar loop skips: beyond the cutoff, or on an
    // unsoftened source, where 1 / 0 would turn the pull into NaN
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Vector<N> SourceInverseCube<N>(Vector<N> r2, Vector<N> soft2, Vector<N> cutoff2, bool limited)
        where N : IRootFunctions<N>
    {
        var r2s = r2 + soft2;
        var invR3 = Vector.ConditionalSelect(Vector.Equals(r2s, Vector<N>.Zero), Vector<N>.Zero, InverseCube(r2s));
        return limited ? Vector.ConditionalSelect(Vector.LessThanOrEqual(r2, cutoff2), invR3, Vector<N>.Zero) : invR3;
    }
}
