using SPhysics.Mechanics;
using Xunit;

namespace SPhysics.Tests.Mechanics;

public class CenterOfGravityTests
{
    [Fact]
    public void EvalSumsWeightedPositionsOfAllPoints()
    {
        (double X, double Y)[] positions = [(1.0, 1.0), (3.0, 5.0)];
        double[] masses = [1.0, 3.0];
        double[] gravities = [2.0, 2.0];

        var (x, y) = CenterOfGravity.FromPositions<double>(positions, masses, gravities);

        // ((1*1*2) + (3*3*2)) / 8 = 2.5 ; ((1*1*2) + (5*3*2)) / 8 = 4
        Assert.Equal(2.5, x, 10);
        Assert.Equal(4.0, y, 10);
    }

    [Fact]
    public void EvalLeansToTheStrongerGravity()
    {
        (double X, double Y)[] positions = [(0.0, 0.0), (4.0, 0.0)];
        double[] masses = [1.0, 1.0];
        double[] gravities = [1.0, 3.0];

        var (x, _) = CenterOfGravity.FromPositions<double>(positions, masses, gravities);

        Assert.Equal(3.0, x, 10);
    }

    [Fact]
    public void FloatHoldsTheMassOfAStarAtTheDistanceOfAPlanet()
    {
        Assert.Equal((7.5e10f, 7.5e10f), CenterOfGravity.FromPositions<float>([(1.5e11f, 0f), (0f, 1.5e11f)], [2e30f, 2e30f], [1f, 1f]));
    }
}
