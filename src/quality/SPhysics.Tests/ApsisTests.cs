using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests;

public class ApsisTests
{
    [Fact]
    public void ApsidesOfAnEllipseSpanItsMajorAxis()
    {
        Assert.Equal(2.0, Apsis.Pericenter(5.0, 0.6), 12);
        Assert.Equal(8.0, Apsis.Apocenter(5.0, 0.6), 12);
    }

    [Fact]
    public void CircleHasBothApsidesAtItsRadius()
    {
        Assert.Equal(5.0, Apsis.Pericenter(5.0, 0.0));
        Assert.Equal(5.0, Apsis.Apocenter(5.0, 0.0));
    }

    [Theory]
    [InlineData(5.0, 0.0)]
    [InlineData(5.0, 0.6)]
    [InlineData(1.496e11, 0.0167)]
    public void ApsidesGiveBackTheAxisAndTheEccentricity(double semiMajorAxis, double eccentricity)
    {
        var pericenter = Apsis.Pericenter(semiMajorAxis, eccentricity);
        var apocenter = Apsis.Apocenter(semiMajorAxis, eccentricity);

        Assert.Equal(semiMajorAxis, SemiMajorAxis.FromApses(pericenter, apocenter), 12);
        Assert.Equal(eccentricity, OrbitalEccentricity.FromApses(pericenter, apocenter), 12);
    }

    [Fact]
    public void EccentricityOfAnOrbitTouchingTheFocusIsOne()
        => Assert.Equal(1.0, OrbitalEccentricity.FromApses(0.0, 4.0), 12);

    [Fact]
    public void PericenterOfAHyperbolaIsPositive()
        => Assert.Equal(2.0, Apsis.Pericenter(-2.0, 2.0), 12);
}
