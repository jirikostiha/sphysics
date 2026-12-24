using SPhysics.CelestialMechanics;

using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class OrbitalPeriodTests
{
    [Fact]
    public void EarthCirclesTheSunInAYear()
    {
        const double sunMass = 1.98847e30;
        const double astronomicalUnit = 1.495978707e11;
        const double siderealYear = 365.256363004 * 86400;

        double period = OrbitalPeriod.FromSemiMajorAxis(sunMass, astronomicalUnit, GravitationalConstant.Value);

        // within 2e-5: G times the Sun's mass is known only to that, and the Earth's own mass is left out
        Assert.Equal(1.0, period / siderealYear, 4);
    }

    [Fact]
    public void SquareOfThePeriodGrowsWithTheCubeOfTheAxis()
    {
        double near = OrbitalPeriod.FromSemiMajorAxis(1.0, 1.0, 1.0);
        double far = OrbitalPeriod.FromSemiMajorAxis(1.0, 4.0, 1.0);

        Assert.Equal(8.0, far / near, 12);
        Assert.Equal(2.0 * Math.PI, near, 12);
    }

    [Fact]
    public void MeanMotionIsOneTurnPerPeriod()
    {
        // a light body: the sum of the masses is the central mass
        const double mass = 3.0, semiMajorAxis = 2.0, gravitationalConstant = 5.0;
        double period = OrbitalPeriod.FromSemiMajorAxis(mass, semiMajorAxis, gravitationalConstant);

        Assert.Equal(MeanMotion.FromOrbitalPeriod(period), MeanMotion.FromSemiMajorAxis(mass, 0.0, semiMajorAxis, gravitationalConstant), 12);
        Assert.Equal(Math.PI, MeanMotion.FromOrbitalPeriod(2.0), 12);
    }

    [Fact]
    public void MarsComesToOppositionAboutEveryTwoYears()
    {
        // sidereal periods in days; the synodic period of Mars is 779.9 days
        Assert.Equal(779.9, OrbitalPeriod.Synodic(365.256, 686.980), 1);
        Assert.Equal(OrbitalPeriod.Synodic(365.256, 686.980), OrbitalPeriod.Synodic(686.980, 365.256), 9);
    }

    [Fact]
    public void SynodicPeriodOfEqualPeriodsIsInfinite()
        => Assert.Equal(double.PositiveInfinity, OrbitalPeriod.Synodic(2.0, 2.0));

    [Fact]
    public void SinglePrecisionPeriodOfAFarOrbitIsNotOverflowed()
    {
        // 50 astronomical units around the Sun: the cube of the axis is beyond the range of a float
        const float sunMass = 1.98847e30f, semiMajorAxis = 7.4798e12f;
        const double gravitationalConstant = 6.6743e-11;

        float period = OrbitalPeriod.FromSemiMajorAxis(sunMass, semiMajorAxis, (float)gravitationalConstant);
        double expected = OrbitalPeriod.FromSemiMajorAxis(1.98847e30, 7.4798e12, gravitationalConstant);

        Assert.Equal(1.0, period / expected, 5);
    }

    [Fact]
    public void SinglePrecisionMeanMotionOfAFarOrbitIsNotZero()
    {
        const float sunMass = 1.98847e30f, semiMajorAxis = 7.4798e12f;
        const double gravitationalConstant = 6.6743e-11;

        float meanMotion = MeanMotion.FromSemiMajorAxis(sunMass, 0f, semiMajorAxis, (float)gravitationalConstant);
        double expected = MeanMotion.FromSemiMajorAxis(1.98847e30, 0.0, 7.4798e12, gravitationalConstant);

        Assert.Equal(1.0, meanMotion / expected, 5);
    }
}
