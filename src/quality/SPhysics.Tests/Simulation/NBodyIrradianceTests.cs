using Xunit;
using static SPhysics.Tests.Simulation.NBodyGravityKernelTests;
using SPhysics.Simulation;

namespace SPhysics.Tests.Simulation;

public class NBodyIrradianceTests
{
    private const int Runs = 400;

    [Fact]
    public void MatchesTheDirectSumUpToRounding()
    {
        var random = new Random(23);
        for (int run = 0; run < Runs; run++)
        {
            int n = random.Next(0, 70);
            var (x, y, z) = (Values(random, n), Values(random, n), Values(random, n));
            var intensities = Values(random, n).Select(Math.Abs).ToArray();
            var irradiances = new double[n];

            NBodyIrradiance.Soa.ComputeIrradiances<double>(x, y, intensities, .., irradiances);
            AssertClose(DirectSum(x, y, new double[n], intensities), irradiances);

            NBodyIrradiance.Soa.ComputeIrradiances<double>(x, y, z, intensities, .., irradiances);
            AssertClose(DirectSum(x, y, z, intensities), irradiances);
        }
    }

    [Fact]
    public void SeparateRangesGiveTheSameAsAllBodiesAtOnce()
    {
        var random = new Random(29);
        var (x, y, z) = (Values(random, 37), Values(random, 37), Values(random, 37));
        var intensities = Values(random, 37).Select(Math.Abs).ToArray();
        var (whole, split) = (new double[37], new double[37]);

        NBodyIrradiance.Soa.ComputeIrradiances<double>(x, y, z, intensities, .., whole);
        NBodyIrradiance.Soa.ComputeIrradiances<double>(x, y, z, intensities, ..11, split);
        NBodyIrradiance.Soa.ComputeIrradiances<double>(x, y, z, intensities, 11.., split);

        Assert.Equal(whole, split);
    }

    [Fact]
    public void WritesTheTargetsOnly()
    {
        double[] irradiances = [-1, -1, -1];

        NBodyIrradiance.Soa.ComputeIrradiances<double>([0.0, 2.0, 4.0], [0.0, 0.0, 0.0], [8.0, 8.0, 8.0], 1..2, irradiances);

        // two sources of 8 at a distance of 2
        Assert.Equal([-1.0, 4.0, -1.0], irradiances);
    }

    // nine bodies, so that the coincident pair is met by the vector loop and by the scalar one
    [Fact]
    public void SourceAtThePositionOfATargetAddsNothing()
    {
        double[] zeros = new double[9];
        double[] x = [0, 0, 0, 0, 0, 0, 0, 0, 0];
        double[] intensities = [1, 1, 1, 1, 1, 1, 1, 1, 1];
        var irradiances = new double[9];

        NBodyIrradiance.Soa.ComputeIrradiances<double>(x, zeros, intensities, .., irradiances);

        Assert.Equal(zeros, irradiances);
    }

    [Fact]
    public void RunsForNumberTypesWithoutVectors()
    {
        Half[] x = [(Half)0, (Half)2];
        Half[] y = [(Half)0, (Half)0];
        var irradiances = new Half[2];

        NBodyIrradiance.Soa.ComputeIrradiances<Half>(x, y, [(Half)4, (Half)8], .., irradiances);

        Assert.Equal([(Half)2, (Half)1], irradiances);
    }

    [Fact]
    public void RejectsSpansOfDifferentLengthsAndTargetsOutsideTheBodies()
    {
        double[] two = [0, 1];
        double[] three = [0, 1, 2];

        Assert.Throws<ArgumentException>(() => NBodyIrradiance.Soa.ComputeIrradiances<double>(two, three, two, .., new double[2]));
        Assert.Throws<ArgumentException>(() => NBodyIrradiance.Soa.ComputeIrradiances<double>(two, two, two, .., new double[3]));
        Assert.Throws<ArgumentException>(() => NBodyIrradiance.Soa.ComputeIrradiances<double>(two, two, three, two, .., new double[2]));
        Assert.Throws<ArgumentOutOfRangeException>(() => NBodyIrradiance.Soa.ComputeIrradiances<double>(two, two, two, ..3, new double[2]));
    }

    private static double[] DirectSum(double[] x, double[] y, double[] z, double[] intensities)
        => Enumerable.Range(0, x.Length)
            .Select(i => Enumerable.Range(0, x.Length)
                .Where(j => j != i)
                .Sum(j => intensities[j] / (Math.Pow(x[j] - x[i], 2) + Math.Pow(y[j] - y[i], 2) + Math.Pow(z[j] - z[i], 2))))
            .ToArray();

    private static void AssertClose(double[] expected, double[] actual)
    {
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.InRange(Math.Abs(actual[i] - expected[i]), 0, 1e-12 * expected[i]);
        }
    }
}
