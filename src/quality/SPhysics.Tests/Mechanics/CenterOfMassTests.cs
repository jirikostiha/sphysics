using SPhysics.Mechanics;
using Xunit;

namespace SPhysics.Tests.Mechanics;

public class CenterOfMassTests
{
    [Fact]
    public void EvalSumsWeightedPositionsOfAllPoints()
    {
        (double X, double Y)[] positions = [(1.0, 1.0), (3.0, 5.0)];
        double[] masses = [1.0, 3.0];

        var (x, y) = CenterOfMass.FromPositions<double>(positions, masses);

        // ((1*1) + (3*3)) / 4 = 2.5 ; ((1*1) + (5*3)) / 4 = 4
        Assert.Equal(2.5, x, 10);
        Assert.Equal(4.0, y, 10);
    }

    [Fact]
    public void Eval3DSumsWeightedPositionsOfAllPoints()
    {
        (double X, double Y, double Z)[] positions = [(1.0, 1.0, -2.0), (3.0, 5.0, 2.0)];
        double[] masses = [1.0, 3.0];

        var (x, y, z) = CenterOfMass.FromPositions<double>(positions, masses);

        Assert.Equal(2.5, x, 10);
        Assert.Equal(4.0, y, 10);
        Assert.Equal(1.0, z, 10);
    }

    [Fact]
    public void EvalWithoutMassIsNotANumber()
    {
        var (x, y) = CenterOfMass.FromPositions(ReadOnlySpan<(double X, double Y)>.Empty, ReadOnlySpan<double>.Empty);

        Assert.True(double.IsNaN(x));
        Assert.True(double.IsNaN(y));
    }

    [Fact]
    public void EvalRejectsAMassMissing()
    {
        Assert.Throws<ArgumentException>(() => CenterOfMass.FromPositions<double>([(1.0, 1.0), (2.0, 2.0)], [1.0]));
    }

    [Fact]
    public void VelocityIsTheMomentumOverTheMass()
    {
        (double X, double Y, double Z)[] velocities = [(2.0, 0.0, 1.0), (0.0, -1.0, 1.0)];
        double[] masses = [1.0, 3.0];

        var (vx, vy, vz) = CenterOfMass.Velocity<double>(velocities, masses);

        Assert.Equal(0.5, vx, 10);
        Assert.Equal(-0.75, vy, 10);
        Assert.Equal(1.0, vz, 10);
    }

    // m * r of the Sun at the distance of the Earth is 3e41 and leaves float
    [Fact]
    public void FloatHoldsTheMassOfAStarAtTheDistanceOfAPlanet()
    {
        (float X, float Y) star = (1.5e11f, 0f), planet = (0f, 1.5e11f);
        (float X, float Y, float Z) star3 = (1.5e11f, 0f, -1.5e11f), planet3 = (0f, 1.5e11f, -1.5e11f);
        const float mass = 2e30f;

        Assert.Equal((7.5e10f, 7.5e10f), CenterOfMass.FromPositions(star, mass, planet, mass));
        Assert.Equal((7.5e10f, 7.5e10f, -1.5e11f), CenterOfMass.FromPositions(star3, mass, planet3, mass));
        Assert.Equal((7.5e10f, 7.5e10f), CenterOfMass.FromPositions<float>([star, planet], [mass, mass]));
        Assert.Equal((7.5e10f, 7.5e10f, -1.5e11f), CenterOfMass.FromPositions<float>([star3, planet3], [mass, mass]));
    }
}
