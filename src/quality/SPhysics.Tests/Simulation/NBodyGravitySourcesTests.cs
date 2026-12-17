using SPhysics.Simulation;
using Xunit;

namespace SPhysics.Tests.Simulation;

public class NBodyGravitySourcesTests
{
    [Fact]
    public void AddAccelerationsFromSources2DPullsTheBodyTowardTheSource()
    {
        (double X, double Y)[] accelerations = [(1.0, 0.0)];

        NBodyGravity.AddAccelerationsFromSources<double>([(0.0, 0.0)], [2.0], [(0.0, 2.0)], [4.0], 0.0, double.PositiveInfinity, accelerations);

        // G * m / r^2 = 2 * 4 / 4, added to what the buffer held
        Assert.Equal((1.0, 2.0), accelerations[0]);
    }

    [Fact]
    public void AddAccelerationsFromSources3DMatchesTheBodiesOfThatMassWithoutTheirRecoil()
    {
        (double X, double Y, double Z)[] positions = [(0.0, 0.0, 0.0), (1.0, 2.0, 3.0), (-2.0, 1.0, 0.5)];
        (double X, double Y, double Z)[] sources = [(4.0, -1.0, 2.0)];
        var fromSources = new (double X, double Y, double Z)[positions.Length];
        var all = new (double X, double Y, double Z)[positions.Length + 1];

        NBodyGravity.AddAccelerationsFromSources<double>(positions, [1.5, 1.5, 1.5], sources, [7.0], 0.1, double.PositiveInfinity, fromSources);
        // the source as a body, the others massless, so they do not pull each other
        NBodyGravity.ComputeAccelerations<double>([.. positions, sources[0]], [0.0, 0.0, 0.0, 7.0], 1.5, 0.1, all);

        for (int i = 0; i < positions.Length; i++)
        {
            Assert.Equal(all[i].X, fromSources[i].X, 12);
            Assert.Equal(all[i].Y, fromSources[i].Y, 12);
            Assert.Equal(all[i].Z, fromSources[i].Z, 12);
        }
    }

    [Fact]
    public void AddAccelerationsFromSources2DSkipsASourceBeyondTheCutoff()
    {
        (double X, double Y)[] accelerations = [(0.0, 0.0), (0.0, 0.0)];

        NBodyGravity.AddAccelerationsFromSources<double>([(0.0, 0.0), (9.0, 0.0)], [1.0, 1.0], [(10.0, 0.0)], [1.0], 0.0, 2.0, accelerations);

        Assert.Equal((0.0, 0.0), accelerations[0]);
        Assert.Equal((1.0, 0.0), accelerations[1]);
    }

    [Fact]
    public void AddAccelerationsFromSources2DLeavesABodyOnAnUnsoftenedSourceAsItIs()
    {
        (double X, double Y)[] accelerations = [(0.5, 0.5)];

        NBodyGravity.AddAccelerationsFromSources<double>([(1.0, 1.0)], [1.0], [(1.0, 1.0)], [3.0], 0.0, double.PositiveInfinity, accelerations);

        Assert.Equal((0.5, 0.5), accelerations[0]);
    }

    [Fact]
    public void AddAccelerationsFromSources2DMatchesTheScalarCodeAndEveryBodyAlone()
    {
        // more bodies than lanes, so most run in vectors and the rest in scalar code; one sits on an unsoftened
        // source and one lies beyond the cutoff of the other
        var positions = Enumerable.Range(0, 19).Select(i => (X: 0.37f * i - 3f, Y: 1.9f - 0.21f * i)).ToArray();
        positions[4] = (2f, 1f);
        positions[11] = (40f, 0f);
        float[] constants = [.. Enumerable.Range(0, 19).Select(i => 0.5f + 0.1f * i)];
        (float X, float Y)[] sources = [(2f, 1f), (-1f, -2f)];
        float[] masses = [3f, 5f];
        var together = positions.Select(p => (X: 0.25f, Y: -0.5f)).ToArray();

        NBodyGravity.AddAccelerationsFromSources<float>(positions, constants, sources, masses, 0f, 30f, together);
        var scalar = positions.Select(p => (X: 0.25f, Y: -0.5f)).ToArray();
        NBodyGravity.Scalar.AddAccelerationsFromSources<float>(positions, constants, sources, masses, 0f, 30f, scalar);

        Assert.Equal(scalar, together);
        for (int i = 0; i < positions.Length; i++)
        {
            (float X, float Y)[] alone = [(0.25f, -0.5f)];
            NBodyGravity.AddAccelerationsFromSources<float>([positions[i]], [constants[i]], sources, masses, 0f, 30f, alone);
            Assert.Equal(alone[0], together[i]);
        }
    }

    [Fact]
    public void AddAccelerationsFromSources3DMatchesTheScalarCodeAndEveryBodyAlone()
    {
        var positions = Enumerable.Range(0, 11).Select(i => (X: 0.4 * i - 2.0, Y: 1.5 - 0.3 * i, Z: 0.1 * i)).ToArray();
        positions[2] = (40.0, 0.0, 0.0);
        double[] constants = [.. Enumerable.Range(0, 11).Select(i => 1.0 + 0.2 * i)];
        (double X, double Y, double Z)[] sources = [(1.0, 1.0, 1.0), (-3.0, 0.5, 2.0), (0.0, -2.0, -1.0)];
        double[] masses = [2.0, 7.0, 0.5];
        var together = new (double X, double Y, double Z)[positions.Length];

        NBodyGravity.AddAccelerationsFromSources<double>(positions, constants, sources, masses, 0.05, 30.0, together);
        var scalar = new (double X, double Y, double Z)[positions.Length];
        NBodyGravity.Scalar.AddAccelerationsFromSources<double>(positions, constants, sources, masses, 0.05, 30.0, scalar);

        Assert.Equal(scalar, together);
        for (int i = 0; i < positions.Length; i++)
        {
            var alone = new (double X, double Y, double Z)[1];
            NBodyGravity.AddAccelerationsFromSources<double>([positions[i]], [constants[i]], sources, masses, 0.05, 30.0, alone);
            Assert.Equal(alone[0], together[i]);
        }
    }

    [Fact]
    public void AddAccelerationsFromSourcesOverSpansMatchesTheOneOverTuples()
    {
        (double X, double Y)[] positions = [(0.0, 0.0), (1.0, 2.0), (-2.0, 1.0), (3.0, -1.0), (0.5, 0.5)];
        double[] constants = [1.0, 2.0, 0.5, 1.5, 1.0];
        (double X, double Y)[] sources = [(4.0, -1.0), (-1.0, 3.0)];
        double[] masses = [7.0, 2.0];
        var tuples = positions.Select(p => (X: 1.0, Y: -1.0)).ToArray();
        double[] ax = [.. tuples.Select(a => a.X)];
        double[] ay = [.. tuples.Select(a => a.Y)];

        NBodyGravity.AddAccelerationsFromSources<double>(positions, constants, sources, masses, 0.1, double.PositiveInfinity, tuples);
        NBodyGravity.Soa.AddAccelerationsFromSources<double>(
            [.. positions.Select(p => p.X)], [.. positions.Select(p => p.Y)], constants,
            [.. sources.Select(s => s.X)], [.. sources.Select(s => s.Y)], masses, 0.1, double.PositiveInfinity, ax, ay);

        Assert.Equal(tuples, ax.Zip(ay));
    }

    [Fact]
    public void AddAccelerationsFromSources2DRejectsSourcesWithoutAMassEach()
    {
        var accelerations = new (double X, double Y)[1];

        Assert.Throws<ArgumentException>(() => NBodyGravity.AddAccelerationsFromSources<double>(
            [(0.0, 0.0)], [1.0], [(1.0, 0.0), (2.0, 0.0)], [1.0], 0.0, double.PositiveInfinity, accelerations));
    }
}
