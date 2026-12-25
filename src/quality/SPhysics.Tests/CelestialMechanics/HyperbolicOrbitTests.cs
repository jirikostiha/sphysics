using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class HyperbolicOrbitTests
{
    [Theory]
    [InlineData(1.5)]
    [InlineData(1.0001)]
    [InlineData(5.0)]
    [InlineData(100.0)]
    public void HyperbolicAnomalySolvesKeplersEquation(double eccentricity)
    {
        foreach (double meanAnomaly in new[] { 0.0, 1e-9, 0.01, 0.5, 3.0, -7.0, 50.0, 1e4, -1e8 })
        {
            double anomaly = HyperbolicAnomaly.FromMeanAnomaly(meanAnomaly, eccentricity);

            double residual = MeanAnomaly.FromHyperbolicAnomaly(anomaly, eccentricity) - meanAnomaly;

            Assert.InRange(Math.Abs(residual), 0.0, 1e-12 * Math.Max(1.0, Math.Abs(meanAnomaly)));
        }
    }

    [Fact]
    public void HyperbolicAnomalyIsZeroAtThePericenter()
        => Assert.Equal(0.0, HyperbolicAnomaly.FromMeanAnomaly(0.0, 2.0));

    [Theory]
    [InlineData(0.0)]
    [InlineData(1.2)]
    [InlineData(-2.0)]
    public void HyperbolicAnomalyFromTrueAnomalyInvertsTrueAnomaly(double hyperbolicAnomaly)
        => Assert.Equal(
            hyperbolicAnomaly,
            HyperbolicAnomaly.FromTrueAnomaly(TrueAnomaly.FromHyperbolicAnomaly(hyperbolicAnomaly, 1.8), 1.8),
            10);

    [Fact]
    public void TrueAnomalyStaysWithinTheAsymptotes()
    {
        double asymptote = TrueAnomaly.Asymptote(2.0);

        Assert.Equal(2.0 * Math.PI / 3.0, asymptote, 12);
        Assert.InRange(TrueAnomaly.FromHyperbolicAnomaly(30.0, 2.0), 0.0, asymptote);
    }

    [Fact]
    public void TurnAngleIsTwiceTheAsymptoteLessPi()
    {
        Assert.Equal(2.0 * TrueAnomaly.Asymptote(1.7) - Math.PI, TurnAngle.FromEccentricity(1.7), 12);
        Assert.Equal(Math.PI / 3.0, TurnAngle.FromEccentricity(2.0), 12);
    }

    [Fact]
    public void ExcessVelocityAndCharacteristicEnergyAgreeWithTheEnergy()
    {
        // G * M = 6, a = -3: energy = -G * M / (2 * a) = 1
        double excess = ExcessVelocity.FromSemiMajorAxis(3.0, -3.0, 2.0);

        Assert.Equal(Math.Sqrt(2.0), excess, 12);
        Assert.Equal(excess, ExcessVelocity.FromSpecificOrbitalEnergy(1.0), 12);
        Assert.Equal(2.0, CharacteristicEnergy.FromSemiMajorAxis(3.0, -3.0, 2.0), 12);
        Assert.Equal(2.0, CharacteristicEnergy.FromExcessVelocity(excess), 12);
        Assert.Equal(2.0, CharacteristicEnergy.FromSpecificOrbitalEnergy(1.0), 12);
    }

    [Fact]
    public void ExcessVelocityIsTheLimitOfTheVisViva()
    {
        // v^2 = G * M * (2 / r - 1 / a) far away
        double speed = Math.Sqrt(6.0 * (2.0 / 1e12 + 1.0 / 3.0));

        Assert.Equal(speed, ExcessVelocity.FromSemiMajorAxis(3.0, -3.0, 2.0), 9);
    }

    [Fact]
    public void ImpactParameterIsTheMinorRadiusAndAgreesWithTheAngularMomentum()
    {
        // a = -4, e = 1.25: b = 3
        const double mass = 3.0, gravitationalConstant = 2.0, semiMajorAxis = -4.0, eccentricity = 1.25;
        double impact = ImpactParameter.FromSemiMajorAxis(semiMajorAxis, eccentricity);
        double momentum = Math.Sqrt(gravitationalConstant * mass * SemiLatusRectum.FromSemiMajorAxis(semiMajorAxis, eccentricity));

        Assert.Equal(3.0, impact, 12);
        Assert.Equal(impact, ImpactParameter.FromExcessVelocity(momentum, ExcessVelocity.FromSemiMajorAxis(mass, semiMajorAxis, gravitationalConstant)), 12);
    }

    [Fact]
    public void MeanMotionOfAHyperbolaUsesTheMagnitudeOfTheSemiMajorAxis()
        => Assert.Equal(MeanMotion.FromSemiMajorAxis(1.0, 2.0, 4.0, 1.5), MeanMotion.FromSemiMajorAxis(1.0, 2.0, -4.0, 1.5), 15);

    [Theory]
    [InlineData(1e-6)]
    [InlineData(1e-10)]
    [InlineData(1e-14)]
    public void HyperbolicAnomalyKeepsThePrecisionNextToThePericenterOfAnAlmostParabolicOrbit(double excess)
    {
        double eccentricity = 1.0 + excess;
        excess = eccentricity - 1.0; // as the number holds it
        foreach (double anomaly in new[] { 1e-6, 1e-5, 1e-4, 1e-3, 0.01 })
        {
            // M = (e - 1) * H + e * (H^3 / 6 + H^5 / 120 + H^7 / 5040)
            double square = anomaly * anomaly;
            double mean = anomaly * (excess + eccentricity * square / 6.0 * (1.0 + square / 20.0 * (1.0 + square / 42.0)));

            Assert.Equal(1.0, MeanAnomaly.FromHyperbolicAnomaly(anomaly, eccentricity) / mean, 13);
            Assert.Equal(1.0, HyperbolicAnomaly.FromMeanAnomaly(mean, eccentricity) / anomaly, 13);
        }
    }
}
