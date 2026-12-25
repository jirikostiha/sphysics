using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class EccentricAnomalyTests
{
    [Theory]
    [InlineData(0.0)]
    [InlineData(0.1)]
    [InlineData(0.5)]
    [InlineData(0.9)]
    [InlineData(0.999)]
    public void SolvesKeplersEquation(double eccentricity)
    {
        for (double meanAnomaly = -10.0; meanAnomaly <= 10.0; meanAnomaly += 0.37)
        {
            var eccentricAnomaly = EccentricAnomaly.FromMeanAnomaly(meanAnomaly, eccentricity);

            Assert.Equal(meanAnomaly, MeanAnomaly.FromEccentricAnomaly(eccentricAnomaly, eccentricity), 12);
        }
    }

    [Fact]
    public void EqualsMeanAnomalyOnCircularOrbit()
        => Assert.Equal(2.5, EccentricAnomaly.FromMeanAnomaly(2.5, 0.0));

    [Fact]
    public void KeepsTheApsides()
    {
        Assert.Equal(0.0, EccentricAnomaly.FromMeanAnomaly(0.0, 0.7), 12);
        Assert.Equal(Math.PI, EccentricAnomaly.FromMeanAnomaly(Math.PI, 0.7), 12);
        Assert.Equal(3.0 * Math.PI, EccentricAnomaly.FromMeanAnomaly(3.0 * Math.PI, 0.7), 12);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.3)]
    [InlineData(0.9)]
    public void FromTrueAnomalyInvertsTrueAnomaly(double eccentricity)
    {
        for (double eccentricAnomaly = -3.1; eccentricAnomaly <= 3.1; eccentricAnomaly += 0.31)
        {
            var trueAnomaly = TrueAnomaly.FromEccentricAnomaly(eccentricAnomaly, eccentricity);

            Assert.Equal(eccentricAnomaly, EccentricAnomaly.FromTrueAnomaly(trueAnomaly, eccentricity), 12);
        }
    }

    [Fact]
    public void FromTrueAnomalyKeepsTheApsides()
    {
        Assert.Equal(0.0, EccentricAnomaly.FromTrueAnomaly(0.0, 0.7), 12);
        Assert.Equal(Math.PI, EccentricAnomaly.FromTrueAnomaly(Math.PI, 0.7), 12);
    }

    [Fact]
    public void AnomaliesRunTheWholeChainBack()
    {
        // mean -> eccentric -> true -> eccentric -> mean
        const double meanAnomaly = 2.0, eccentricity = 0.6;
        var trueAnomaly = TrueAnomaly.FromEccentricAnomaly(EccentricAnomaly.FromMeanAnomaly(meanAnomaly, eccentricity), eccentricity);

        Assert.Equal(meanAnomaly, MeanAnomaly.FromEccentricAnomaly(EccentricAnomaly.FromTrueAnomaly(trueAnomaly, eccentricity), eccentricity), 12);
    }

    [Fact]
    public void WorksInSinglePrecision()
    {
        var eccentricAnomaly = EccentricAnomaly.FromMeanAnomaly(1.0f, 0.5f);

        Assert.Equal(1.0f, MeanAnomaly.FromEccentricAnomaly(eccentricAnomaly, 0.5f), 5);
    }

    [Fact]
    public void ConvergesNextToThePericenterOfAnAlmostParabolicOrbit()
    {
        // so near the pericenter sin(E) = E, which leaves E = M / (1 - e)
        const double eccentricity = 1.0 - 1e-12, meanAnomaly = 1e-22;

        Assert.Equal(1.0, EccentricAnomaly.FromMeanAnomaly(meanAnomaly, eccentricity) / (meanAnomaly / (1.0 - eccentricity)), 3);
    }

    [Theory]
    [InlineData(1e-6)]
    [InlineData(1e-10)]
    [InlineData(1e-14)]
    public void KeepsThePrecisionNextToThePericenterOfAnAlmostParabolicOrbit(double deficit)
    {
        double eccentricity = 1.0 - deficit;
        deficit = 1.0 - eccentricity; // as the number holds it
        foreach (double anomaly in new[] { 1e-6, 1e-5, 1e-4, 1e-3, 0.01 })
        {
            // M = (1 - e) * E + e * (E^3 / 6 - E^5 / 120 + E^7 / 5040)
            double square = anomaly * anomaly;
            double mean = anomaly * (deficit + eccentricity * square / 6.0 * (1.0 - square / 20.0 * (1.0 - square / 42.0)));

            Assert.Equal(1.0, MeanAnomaly.FromEccentricAnomaly(anomaly, eccentricity) / mean, 13);
            Assert.Equal(1.0, EccentricAnomaly.FromMeanAnomaly(mean, eccentricity) / anomaly, 13);
        }
    }
}
