using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class OrbitStateFromElementsTests
{
    private const double Mass = 3.0;
    private const double GravitationalConstant = 2.0;
    private const double Mu = Mass * GravitationalConstant;

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.6)]
    [InlineData(1.0)]
    [InlineData(2.5)]
    public void FromOrbitalElementsInvertsOrbitalElements(double eccentricity)
    {
        const double p = 3.0, inclination = 0.8, node = -1.2, pericenter = 0.6, trueAnomaly = 1.1;
        var (position, velocity) = OrbitalStateVectors.FromOrbitalElements(p, eccentricity, inclination, node, pericenter, trueAnomaly, Mass, GravitationalConstant);
        var elements = OrbitalElements.FromStateVectors(position, velocity, Mass, GravitationalConstant);

        Assert.Equal(eccentricity, elements.Eccentricity, 10);
        Assert.Equal(inclination, elements.Inclination, 10);
        Assert.Equal(node, elements.LongitudeOfAscendingNode, 10);
        if (eccentricity > 0.0)
        {
            Assert.Equal(pericenter, elements.ArgumentOfPericenter, 10);
            Assert.Equal(trueAnomaly, elements.TrueAnomaly, 10);
        }

        if (eccentricity != 1.0)
            Assert.Equal(p, SemiLatusRectum.FromSemiMajorAxis(elements.SemiMajorAxis, elements.Eccentricity), 9);
    }

    [Fact]
    public void FromOrbitalElementsMatchesThePerifocalStateOfAnEllipse()
    {
        const double a = 5.0, e = 0.6, eccentricAnomaly = 1.3;
        double trueAnomaly = TrueAnomaly.FromEccentricAnomaly(eccentricAnomaly, e);
        var (position, velocity) = OrbitalStateVectors.FromOrbitalElements(SemiLatusRectum.FromSemiMajorAxis(a, e), e, 0.0, 0.0, 0.0, trueAnomaly, Mass, GravitationalConstant);
        var perifocalPosition = OrbitalStateVectors.FromEccentricAnomaly(a, e, eccentricAnomaly);
        var perifocalVelocity = OrbitalVelocity.FromEccentricAnomaly(a, e, eccentricAnomaly, Mass, GravitationalConstant);

        OrbitPropagationTests.AssertClose((perifocalPosition.X, perifocalPosition.Y, 0.0), position, 1e-12);
        OrbitPropagationTests.AssertClose((perifocalVelocity.X, perifocalVelocity.Y, 0.0), velocity, 1e-12);
    }

    [Fact]
    public void UniversalAnomalyIsTheScaledEccentricAnomalyOnAnEllipse()
    {
        // from the pericenter of a = 4, e = 0.5: chi = sqrt(a) * E
        const double a = 4.0, e = 0.5, time = 2.0;
        double meanMotion = Math.Sqrt(Mu / (a * a * a));
        double eccentricAnomaly = EccentricAnomaly.FromMeanAnomaly(meanMotion * time, e);

        Assert.Equal(Math.Sqrt(a) * eccentricAnomaly, UniversalAnomaly.FromTime(Mass, a * (1.0 - e), 0.0, 1.0 / a, time, GravitationalConstant), 12);
    }

    [Fact]
    public void LagrangeCoefficientsAtTheStartAreTheIdentity()
    {
        var (f, g) = LagrangeCoefficients.Position(Mass, 2.0, 0.0, 0.3, 0.0, GravitationalConstant);
        var (fDot, gDot) = LagrangeCoefficients.Velocity(Mass, 2.0, 2.0, 0.0, 0.3, GravitationalConstant);

        Assert.Equal((1.0, 0.0, 0.0, 1.0), (f, g, fDot, gDot));
    }
}
