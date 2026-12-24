using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class ParabolicOrbitTests
{
    private const double Mass = 3.0;
    private const double GravitationalConstant = 2.0;
    private const double SemiLatusRectum = 4.0;

    [Theory]
    [InlineData(0.0)]
    [InlineData(1e-6)]
    [InlineData(0.8)]
    [InlineData(-2.5)]
    [InlineData(3.1)]
    public void ParabolicAnomalyFromTimeInvertsBarkersEquation(double trueAnomaly)
    {
        double anomaly = ParabolicAnomaly.FromTrueAnomaly(trueAnomaly);
        double time = TimeOfFlight.FromParabolicAnomaly(Mass, SemiLatusRectum, anomaly, GravitationalConstant);

        Assert.Equal(anomaly, ParabolicAnomaly.FromTime(Mass, SemiLatusRectum, time, GravitationalConstant), 10);
        Assert.Equal(trueAnomaly, TrueAnomaly.FromParabolicAnomaly(anomaly), 10);
    }

    [Fact]
    public void TimeToTheEndOfTheSemiLatusRectum()
    {
        // D = 1: t = sqrt(p^3 / mu) / 2 * 4/3 = 2/3 * sqrt(64 / 6)
        Assert.Equal(2.0 / 3.0 * Math.Sqrt(64.0 / 6.0), TimeOfFlight.FromParabolicAnomaly(Mass, SemiLatusRectum, 1.0, GravitationalConstant), 12);
    }

    [Fact]
    public void ParabolicAnomalyIsOddInTime()
        => Assert.Equal(
            -ParabolicAnomaly.FromTime(Mass, SemiLatusRectum, 7.0, GravitationalConstant),
            ParabolicAnomaly.FromTime(Mass, SemiLatusRectum, -7.0, GravitationalConstant),
            15);

    [Fact]
    public void SinglePrecisionTimeOfFlightOfAFarOrbitIsNotOverflowed()
    {
        // p = 1.5e13 m, 100 astronomical units: the cube of the semi-latus rectum is beyond the range of a float
        const float sunMass = 1.98847e30f, semiLatusRectum = 1.5e13f;
        const double gravitationalConstant = 6.6743e-11;

        float time = TimeOfFlight.FromParabolicAnomaly(sunMass, semiLatusRectum, 1f, (float)gravitationalConstant);
        double expected = TimeOfFlight.FromParabolicAnomaly(1.98847e30, 1.5e13, 1.0, gravitationalConstant);

        Assert.Equal(1.0, time / expected, 5);
    }

    [Fact]
    public void SinglePrecisionParabolicAnomalyOfAFarOrbitIsNotZero()
    {
        const float sunMass = 1.98847e30f, semiLatusRectum = 1.5e13f;
        const double gravitationalConstant = 6.6743e-11;

        float anomaly = ParabolicAnomaly.FromTime(sunMass, semiLatusRectum, 1e8f, (float)gravitationalConstant);
        double expected = ParabolicAnomaly.FromTime(1.98847e30, 1.5e13, 1e8, gravitationalConstant);

        Assert.Equal(1.0, anomaly / expected, 5);
    }
}
