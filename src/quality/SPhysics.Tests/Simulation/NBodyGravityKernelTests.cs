using SPhysics.Simulation;
using Xunit;

namespace SPhysics.Tests.Simulation;

public class NBodyGravityKernelTests
{
    private const int Runs = 400;

    [Fact]
    public void SoaMatchesTheDirectSumUpToRounding()
    {
        var random = new Random(5);
        for (int run = 0; run < Runs; run++)
        {
            int n = random.Next(0, 70);
            var (x, y, z) = (Values(random, n), Values(random, n), Values(random, n));
            var masses = Values(random, n).Select(Math.Abs).ToArray();
            var constants = Values(random, n).Select(v => Math.Abs(v) / 50).ToArray();
            var shared = Enumerable.Repeat(0.7, n).ToArray();
            var zeros = new double[n];
            var (ax, ay, az) = (new double[n], new double[n], new double[n]);

            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, masses, constants, 0.3, ax, ay);
            AssertClose(DirectSum(x, y, zeros, masses, constants, 0.3), ax, ay, zeros);

            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, masses, 0.7, 0.3, ax, ay);
            AssertClose(DirectSum(x, y, zeros, masses, shared, 0.3), ax, ay, zeros);

            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, constants, 0.3, ax, ay, az);
            AssertClose(DirectSum(x, y, z, masses, constants, 0.3), ax, ay, az);

            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, 0.7, 0.3, ax, ay, az);
            AssertClose(DirectSum(x, y, z, masses, shared, 0.3), ax, ay, az);
        }
    }

    [Fact]
    public void ScalarMatchesTheDirectSumUpToRounding()
    {
        var random = new Random(11);
        for (int run = 0; run < Runs; run++)
        {
            int n = random.Next(0, 40);
            var (x, y, z) = (Values(random, n), Values(random, n), Values(random, n));
            var masses = Values(random, n).Select(Math.Abs).ToArray();
            var constants = Values(random, n).Select(v => Math.Abs(v) / 50).ToArray();
            var shared = Enumerable.Repeat(0.7, n).ToArray();
            var zeros = new double[n];
            var planarPositions = x.Zip(y).ToArray();
            var spatialPositions = Spatial(x, y, z);
            var planar = new (double X, double Y)[n];
            var spatial = new (double X, double Y, double Z)[n];

            NBodyGravity.Scalar.ComputeAccelerations<double>(planarPositions, masses, constants, 0.3, planar);
            AssertClose(DirectSum(x, y, zeros, masses, constants, 0.3), planar.Select(a => (a.X, a.Y, 0.0)).ToArray());

            NBodyGravity.Scalar.ComputeAccelerations<double>(planarPositions, masses, 0.7, 0.3, planar);
            AssertClose(DirectSum(x, y, zeros, masses, shared, 0.3), planar.Select(a => (a.X, a.Y, 0.0)).ToArray());

            NBodyGravity.Scalar.ComputeAccelerations<double>(spatialPositions, masses, constants, 0.3, spatial);
            AssertClose(DirectSum(x, y, z, masses, constants, 0.3), spatial);

            NBodyGravity.Scalar.ComputeAccelerations<double>(spatialPositions, masses, 0.7, 0.3, spatial);
            AssertClose(DirectSum(x, y, z, masses, shared, 0.3), spatial);
        }
    }

    [Fact]
    public void ScalarRejectsSpansOfDifferentLengths()
    {
        var two = new (double X, double Y)[2];
        var twoSpatial = new (double X, double Y, double Z)[2];

        Assert.Throws<ArgumentException>(() => NBodyGravity.Scalar.ComputeAccelerations<double>(two, [1.0], 1.0, 0.0, new (double X, double Y)[2]));
        Assert.Throws<ArgumentException>(() => NBodyGravity.Scalar.ComputeAccelerations<double>(two, [1.0, 1.0], [1.0], 0.0, new (double X, double Y)[2]));
        Assert.Throws<ArgumentException>(() => NBodyGravity.Scalar.ComputeAccelerations<double>(twoSpatial, [1.0, 1.0], 1.0, 0.0, new (double X, double Y, double Z)[3]));
        Assert.Throws<ArgumentException>(() => NBodyGravity.Scalar.ComputeAccelerations<double>(twoSpatial, [1.0, 1.0], [1.0, 1.0, 1.0], 0.0, new (double X, double Y, double Z)[2]));
    }

    [Fact]
    public void TupleOverloadsRunTheSoaKernel()
    {
        var random = new Random(3);
        for (int run = 0; run < Runs; run++)
        {
            int n = random.Next(0, 40);
            var (x, y, z) = (Values(random, n), Values(random, n), Values(random, n));
            var masses = Values(random, n).Select(Math.Abs).ToArray();
            var constants = Values(random, n).Select(v => Math.Abs(v) / 50).ToArray();
            var (ax, ay, az) = (new double[n], new double[n], new double[n]);
            var planar = new (double X, double Y)[n];
            var spatial = new (double X, double Y, double Z)[n];

            NBodyGravity.ComputeAccelerations<double>(x.Zip(y).ToArray(), masses, constants, 0.3, planar);
            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, masses, constants, 0.3, ax, ay);
            Assert.Equal(ax.Zip(ay), planar);

            NBodyGravity.ComputeAccelerations<double>(Spatial(x, y, z), masses, 0.7, 0.3, spatial);
            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, 0.7, 0.3, ax, ay, az);
            Assert.Equal(Spatial(ax, ay, az), spatial);
        }
    }

    [Fact]
    public void SoaWithEqualConstantsPerBodyMatchesTheSharedConstant()
    {
        var random = new Random(7);
        var (x, y, z) = (Values(random, 37), Values(random, 37), Values(random, 37));
        var masses = Values(random, 37).Select(Math.Abs).ToArray();
        var (ax1, ay1, az1) = (new double[37], new double[37], new double[37]);
        var (ax2, ay2, az2) = (new double[37], new double[37], new double[37]);

        NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, Enumerable.Repeat(0.7, 37).ToArray(), 0.1, ax1, ay1, az1);
        NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, 0.7, 0.1, ax2, ay2, az2);

        Assert.Equal(ax2, ax1);
        Assert.Equal(ay2, ay1);
        Assert.Equal(az2, az1);
    }

    [Fact]
    public void SoaRunsTheScalarKernelForNumberTypesWithoutVectors()
    {
        Half[] x = [(Half)0, (Half)2];
        Half[] y = [(Half)0, (Half)0];
        var (ax, ay) = (new Half[2], new Half[2]);

        NBodyGravity.Soa.ComputeAccelerations<Half>(x, y, [(Half)1, (Half)4], (Half)1, (Half)0, ax, ay);

        // G * m / r^2 with r = 2, pointing at the other body
        Assert.Equal((Half)1, ax[0]);
        Assert.Equal((Half)(-0.25), ax[1]);
    }

    [Fact]
    public void SoaRejectsSpansOfDifferentLengths()
    {
        double[] two = [0, 1];
        double[] three = [0, 1, 2];

        Assert.Throws<ArgumentException>(() => NBodyGravity.Soa.ComputeAccelerations<double>(two, three, two, 1.0, 0.0, new double[2], new double[2]));
        Assert.Throws<ArgumentException>(() => NBodyGravity.Soa.ComputeAccelerations<double>(two, two, two, three, 0.0, new double[2], new double[2]));
        Assert.Throws<ArgumentException>(() => NBodyGravity.Soa.ComputeAccelerations<double>(two, two, two, [], 0.0, new double[2], new double[2]));
        Assert.Throws<ArgumentException>(() => NBodyGravity.Soa.ComputeAccelerations<double>(two, two, three, two, 1.0, 0.0, new double[2], new double[2], new double[2]));
        Assert.Throws<ArgumentException>(() => NBodyGravity.Soa.ComputeAccelerations<double>(two, two, [], two, 1.0, 0.0, new double[2], new double[2], new double[2]));
        Assert.Throws<ArgumentException>(() => NBodyGravity.Soa.ComputeAccelerations<double>(two, two, two, two, 1.0, 0.0, new double[2], new double[2], new double[3]));
    }

    [Fact]
    public void CutoffMatchesTheDirectSumOfThePairsWithinIt()
    {
        const double cutoff = 80;
        var random = new Random(13);
        for (int run = 0; run < Runs; run++)
        {
            int n = random.Next(0, 70);
            var (x, y, z) = (Values(random, n), Values(random, n), Values(random, n));
            var masses = Values(random, n).Select(Math.Abs).ToArray();
            var constants = Values(random, n).Select(v => Math.Abs(v) / 50).ToArray();
            var zeros = new double[n];
            var planarExpected = DirectSum(x, y, zeros, masses, constants, 0.3, cutoff);
            var spatialExpected = DirectSum(x, y, z, masses, constants, 0.3, cutoff);
            var (ax, ay, az) = (new double[n], new double[n], new double[n]);
            var planar = new (double X, double Y)[n];
            var spatial = new (double X, double Y, double Z)[n];

            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, masses, constants, 0.3, cutoff, ax, ay);
            AssertClose(planarExpected, ax, ay, zeros);

            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, constants, 0.3, cutoff, ax, ay, az);
            AssertClose(spatialExpected, ax, ay, az);

            NBodyGravity.Scalar.ComputeAccelerations<double>(x.Zip(y).ToArray(), masses, constants, 0.3, cutoff, planar);
            AssertClose(planarExpected, planar.Select(a => (a.X, a.Y, 0.0)).ToArray());

            NBodyGravity.Scalar.ComputeAccelerations<double>(Spatial(x, y, z), masses, constants, 0.3, cutoff, spatial);
            AssertClose(spatialExpected, spatial);

            NBodyGravity.ComputeAccelerations<double>(x.Zip(y).ToArray(), masses, constants, 0.3, cutoff, planar);
            AssertClose(planarExpected, planar.Select(a => (a.X, a.Y, 0.0)).ToArray());

            NBodyGravity.ComputeAccelerations<double>(Spatial(x, y, z), masses, constants, 0.3, cutoff, spatial);
            AssertClose(spatialExpected, spatial);
        }
    }

    // float fills twice as many lanes of a vector as double, so the mask of the cutoff runs at another width
    [Fact]
    public void CutoffOfFloatBodiesMatchesTheDirectSumOfThePairsWithinIt()
    {
        const double cutoff = 80;
        var random = new Random(19);
        for (int run = 0; run < Runs; run++)
        {
            int n = random.Next(0, 70);
            var (x, y, z) = (Floats(Values(random, n)), Floats(Values(random, n)), Floats(Values(random, n)));
            var masses = Floats(Values(random, n).Select(Math.Abs));
            var constants = Floats(Values(random, n).Select(v => Math.Abs(v) / 50));
            var zeros = new double[n];
            var (ax, ay, az) = (new float[n], new float[n], new float[n]);

            NBodyGravity.Soa.ComputeAccelerations<float>(x, y, masses, constants, 0.3f, (float)cutoff, ax, ay);
            AssertClose(DirectSum(Doubles(x), Doubles(y), zeros, Doubles(masses), Doubles(constants), 0.3f, cutoff), Doubles(ax), Doubles(ay), zeros, 1e-5);

            NBodyGravity.Soa.ComputeAccelerations<float>(x, y, z, masses, constants, 0.3f, (float)cutoff, ax, ay, az);
            AssertClose(DirectSum(Doubles(x), Doubles(y), Doubles(z), Doubles(masses), Doubles(constants), 0.3f, cutoff), Doubles(ax), Doubles(ay), Doubles(az), 1e-5);
        }

        static float[] Floats(IEnumerable<double> values) => values.Select(v => (float)v).ToArray();
        static double[] Doubles(float[] values) => values.Select(v => (double)v).ToArray();
    }

    [Fact]
    public void InfiniteCutoffGivesTheAccelerationsWithoutACutoff()
    {
        var random = new Random(17);
        var (x, y, z) = (Values(random, 37), Values(random, 37), Values(random, 37));
        var masses = Values(random, 37).Select(Math.Abs).ToArray();
        var constants = Values(random, 37).Select(v => Math.Abs(v) / 50).ToArray();
        var (ax1, ay1, az1) = (new double[37], new double[37], new double[37]);
        var (ax2, ay2, az2) = (new double[37], new double[37], new double[37]);
        var (spatial1, spatial2) = (new (double X, double Y, double Z)[37], new (double X, double Y, double Z)[37]);

        NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, constants, 0.1, ax1, ay1, az1);
        NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, constants, 0.1, double.PositiveInfinity, ax2, ay2, az2);
        NBodyGravity.Scalar.ComputeAccelerations<double>(Spatial(x, y, z), masses, constants, 0.1, spatial1);
        NBodyGravity.Scalar.ComputeAccelerations<double>(Spatial(x, y, z), masses, constants, 0.1, double.PositiveInfinity, spatial2);

        Assert.Equal(ax1, ax2);
        Assert.Equal(ay1, ay2);
        Assert.Equal(az1, az2);
        Assert.Equal(spatial1, spatial2);
    }

    [Theory]
    [InlineData(2.0, -0.25)]
    [InlineData(1.999, 0.0)]
    public void PairAtTheCutoffStillPullsAndAPairBeyondItDoesNot(double cutoff, double expected)
    {
        var (ax, ay) = (new double[2], new double[2]);
        var planar = new (double X, double Y)[2];

        NBodyGravity.Soa.ComputeAccelerations<double>([0.0, 2.0], [0.0, 0.0], [1.0, 4.0], [1.0, 1.0], 0.0, cutoff, ax, ay);
        NBodyGravity.Scalar.ComputeAccelerations<double>([(0.0, 0.0), (2.0, 0.0)], [1.0, 4.0], [1.0, 1.0], 0.0, cutoff, planar);

        // G * m / r^2 with r = 2, pointing at the other body
        Assert.Equal(expected, ax[1]);
        Assert.Equal(expected, planar[1].X);
    }

    [Theory]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    public void CutoffThatIsNoDistanceIsRejected(double cutoff)
    {
        double[] two = [0, 1];

        Assert.Throws<ArgumentOutOfRangeException>(() => NBodyGravity.Soa.ComputeAccelerations<double>(two, two, two, two, 0.0, cutoff, new double[2], new double[2]));
        Assert.Throws<ArgumentOutOfRangeException>(() => NBodyGravity.Scalar.ComputeAccelerations<double>([(0.0, 0.0), (1.0, 1.0)], two, two, 0.0, cutoff, new (double X, double Y)[2]));
        Assert.Throws<ArgumentOutOfRangeException>(() => NBodyGravity.ComputeAccelerations<double>([(0.0, 0.0, 0.0), (1.0, 1.0, 1.0)], two, two, 0.0, cutoff, new (double X, double Y, double Z)[2]));
    }

    [Fact]
    public void MinusZeroCutoffIsTheZeroCutoffAndSkipsEveryPair()
    {
        // -0 is zero, not a negative distance: as 0 it skips every pair apart
        double[] two = [0, 1];
        var accelerations = new double[2];
        var accelerationsY = new double[2];

        NBodyGravity.Soa.ComputeAccelerations<double>(two, two, two, two, 0.0, -0.0, accelerations, accelerationsY);

        Assert.All(accelerations, a => Assert.Equal(0.0, a));
        Assert.All(accelerationsY, a => Assert.Equal(0.0, a));
    }

    [Fact]
    public void RangesOfTargetsMatchTheDirectSumUpToRounding()
    {
        var random = new Random(31);
        for (int run = 0; run < Runs; run++)
        {
            int n = random.Next(0, 70);
            var split = random.Next(0, n + 1);
            var (x, y, z) = (Values(random, n), Values(random, n), Values(random, n));
            var masses = Values(random, n).Select(Math.Abs).ToArray();
            var constants = Values(random, n).Select(v => Math.Abs(v) / 50).ToArray();
            var zeros = new double[n];
            var (ax, ay, az) = (new double[n], new double[n], new double[n]);

            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, masses, constants, 0.3, ..split, ax, ay);
            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, masses, constants, 0.3, split.., ax, ay);
            AssertClose(DirectSum(x, y, zeros, masses, constants, 0.3), ax, ay, zeros);

            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, constants, 0.3, ..split, ax, ay, az);
            NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, constants, 0.3, split.., ax, ay, az);
            AssertClose(DirectSum(x, y, z, masses, constants, 0.3), ax, ay, az);
        }
    }

    // without a softening the pull of a body on itself would be 0 / 0
    [Fact]
    public void RangeOfTargetsWritesThemOnlyAndSkipsTheBodyItself()
    {
        double[] ax = [-1, -1];
        double[] ay = [-1, -1];

        NBodyGravity.Soa.ComputeAccelerations<double>([0.0, 2.0], [0.0, 0.0], [1.0, 4.0], [1.0, 1.0], 0.0, 1..2, ax, ay);

        // G * m / r^2 with r = 2, pointing at the other body
        Assert.Equal([-1.0, -0.25], ax);
        Assert.Equal([-1.0, 0.0], ay);
    }

    [Fact]
    public void RangeOfTargetsRejectsSpansOfDifferentLengthsAndTargetsOutsideTheBodies()
    {
        double[] two = [0, 1];
        double[] three = [0, 1, 2];

        Assert.Throws<ArgumentException>(() => NBodyGravity.Soa.ComputeAccelerations<double>(two, two, two, three, 0.0, .., new double[2], new double[2]));
        Assert.Throws<ArgumentException>(() => NBodyGravity.Soa.ComputeAccelerations<double>(two, two, three, two, two, 0.0, .., new double[2], new double[2], new double[2]));
        Assert.Throws<ArgumentOutOfRangeException>(() => NBodyGravity.Soa.ComputeAccelerations<double>(two, two, two, two, 0.0, ..3, new double[2], new double[2]));
    }

    // every pull summed directly, in a different order than the pair kernel, from the bodies within the cutoff
    private static (double X, double Y, double Z)[] DirectSum(
        double[] x, double[] y, double[] z, double[] masses, double[] constants, double softening, double cutoff = double.PositiveInfinity)
    {
        var accelerations = new (double X, double Y, double Z)[x.Length];
        for (int i = 0; i < x.Length; i++)
        {
            for (int j = 0; j < x.Length; j++)
            {
                if (i == j)
                    continue;

                var (rx, ry, rz) = (x[j] - x[i], y[j] - y[i], z[j] - z[i]);
                if ((rx * rx) + (ry * ry) + (rz * rz) > cutoff * cutoff)
                    continue;

                double k = constants[i] * masses[j] / Math.Pow((rx * rx) + (ry * ry) + (rz * rz) + (softening * softening), 1.5);
                accelerations[i] = (accelerations[i].X + (rx * k), accelerations[i].Y + (ry * k), accelerations[i].Z + (rz * k));
            }
        }

        return accelerations;
    }

    private static void AssertClose((double X, double Y, double Z)[] expected, (double X, double Y, double Z)[] actual)
        => AssertClose(expected, actual.Select(a => a.X).ToArray(), actual.Select(a => a.Y).ToArray(), actual.Select(a => a.Z).ToArray());

    // the pulls on a body may cancel out, so the rounding is measured against the largest acceleration
    private static void AssertClose((double X, double Y, double Z)[] expected, double[] ax, double[] ay, double[] az, double relative = 1e-12)
    {
        double tolerance = relative * expected.Select(a => Math.Abs(a.X) + Math.Abs(a.Y) + Math.Abs(a.Z)).DefaultIfEmpty().Max();
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.InRange(Math.Abs(ax[i] - expected[i].X), 0, tolerance);
            Assert.InRange(Math.Abs(ay[i] - expected[i].Y), 0, tolerance);
            Assert.InRange(Math.Abs(az[i] - expected[i].Z), 0, tolerance);
        }
    }

    private static (double X, double Y, double Z)[] Spatial(double[] x, double[] y, double[] z)
        => Enumerable.Range(0, x.Length).Select(i => (x[i], y[i], z[i])).ToArray();

    internal static double[] Values(Random random, int n)
        => Enumerable.Range(0, n).Select(_ => (random.NextDouble() * 200) - 100).ToArray();

    [Theory]
    [InlineData(3)]
    [InlineData(40)] // whole vectors too
    public void BodiesAtTheSamePlaceDoNotPullOnEachOtherWithoutSoftening(int n)
    {
        // the first two bodies share a place, so the others pull both the same and the pair adds nothing
        var random = new Random(3);
        var (x, y, z) = (Values(random, n), Values(random, n), Values(random, n));
        (x[1], y[1], z[1]) = (x[0], y[0], z[0]);
        var masses = Enumerable.Repeat(2.0, n).ToArray();
        var constants = Enumerable.Repeat(1.0, n).ToArray();
        var (ax, ay, az) = (new double[n], new double[n], new double[n]);

        void AssertPairAgrees()
        {
            Assert.All(ax.Concat(ay).Concat(az), a => Assert.True(double.IsFinite(a)));
            Assert.Equal(ax[0], ax[1], 9);
            Assert.Equal(ay[0], ay[1], 9);
            Assert.Equal(az[0], az[1], 9);
        }

        NBodyGravity.Soa.ComputeAccelerations<double>(x, y, masses, constants, 0.0, ax, ay);
        AssertPairAgrees();
        NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, constants, 0.0, ax, ay, az);
        AssertPairAgrees();
        NBodyGravity.Soa.ComputeAccelerations<double>(x, y, z, masses, constants, 0.0, .., ax, ay, az);
        AssertPairAgrees();

        var planar = new (double X, double Y)[n];
        NBodyGravity.Scalar.ComputeAccelerations<double>(x.Zip(y).ToArray(), masses, constants, 0.0, planar);
        Assert.All(planar, a => Assert.True(double.IsFinite(a.X) && double.IsFinite(a.Y)));

        var spatial = new (double X, double Y, double Z)[n];
        NBodyGravity.Scalar.ComputeAccelerations<double>(Spatial(x, y, z), masses, constants, 0.0, spatial);
        Assert.All(spatial, a => Assert.True(double.IsFinite(a.X) && double.IsFinite(a.Y) && double.IsFinite(a.Z)));
    }
}
