using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class OrbitTimingTests
{
    [Fact]
    public void TimeOfFlightInvertsTheMeanAnomalyFromTime()
    {
        const double meanMotion = 0.3;
        double meanAnomaly = MeanAnomaly.FromTime(1.0, meanMotion, 7.0);

        Assert.Equal(7.0, TimeOfFlight.FromMeanAnomaly(1.0, meanAnomaly, meanMotion), 12);
    }

    [Fact]
    public void TimeOfFlightOfAWholeTurnIsThePeriod()
    {
        double period = OrbitalPeriod.FromSemiMajorAxis(3.0, 5.0, 2.0);
        double meanMotion = MeanMotion.FromOrbitalPeriod(period);

        Assert.Equal(period, TimeOfFlight.FromMeanAnomaly(0.0, 2.0 * Math.PI, meanMotion), 12);
    }

    [Theory]
    [InlineData(0.0, 0.0)]
    [InlineData(1.0, 0.3)]
    [InlineData(-2.0, 0.6)]
    [InlineData(3.0, 0.9)]
    public void TrueAnomalyFromTheMeanAnomalyInvertsKeplersEquation(double meanAnomaly, double eccentricity)
    {
        double trueAnomaly = TrueAnomaly.FromMeanAnomaly(meanAnomaly, eccentricity);
        double eccentricAnomaly = EccentricAnomaly.FromTrueAnomaly(trueAnomaly, eccentricity);

        Assert.Equal(meanAnomaly, MeanAnomaly.FromEccentricAnomaly(eccentricAnomaly, eccentricity), 10);
    }

    [Fact]
    public void TrueAnomalyEqualsTheMeanAnomalyOnACircle()
        => Assert.Equal(1.3, TrueAnomaly.FromMeanAnomaly(1.3, 0.0), 12);

    [Fact]
    public void PeriodOfTwoBodiesIsOneTurnOfTheirMeanMotion()
        => Assert.Equal(
            MeanMotion.FromSemiMajorAxis(3.0, 2.0, 2.0, 1.5),
            MeanMotion.FromOrbitalPeriod(OrbitalPeriod.FromSemiMajorAxis(3.0, 2.0, 2.0, 1.5)),
            12);
}
