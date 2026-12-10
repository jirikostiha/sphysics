using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class EccentricityVectorTests
{
    private const double SemiMajorAxis = 5.0;
    private const double Eccentricity = 0.6;
    private const double Mass = 3.0;
    private const double GravitationalConstant = 2.0;

    [Theory]
    [InlineData(0.0)]
    [InlineData(1.0)]
    [InlineData(-2.5)]
    public void PointsToThePericenterInAPlane(double eccentricAnomaly)
    {
        var position = OrbitalStateVectors.FromEccentricAnomaly(SemiMajorAxis, Eccentricity, eccentricAnomaly);
        var velocity = OrbitalVelocity.FromEccentricAnomaly(SemiMajorAxis, Eccentricity, eccentricAnomaly, Mass, GravitationalConstant);

        var eccentricity = EccentricityVector.FromStateVectors(position, velocity, Mass, GravitationalConstant);

        // perifocal frame: the pericenter is on the X axis
        Assert.Equal(Eccentricity, eccentricity.X, 12);
        Assert.Equal(0.0, eccentricity.Y, 12);
    }

    [Theory]
    [InlineData(0.4, 1.2, 0.7, 1.0)]
    [InlineData(2.5, 3.0, 2.0, -2.0)]
    public void AgreesInAPlaneAndInSpace(double inclination, double ascendingNode, double argumentOfPericenter, double eccentricAnomaly)
    {
        var position = OrbitalStateVectors.FromEccentricAnomaly(SemiMajorAxis, Eccentricity, eccentricAnomaly);
        var velocity = OrbitalVelocity.FromEccentricAnomaly(SemiMajorAxis, Eccentricity, eccentricAnomaly, Mass, GravitationalConstant);

        var eccentricity = EccentricityVector.FromStateVectors(
            OrbitalStateVectors.FromPerifocal(position, ascendingNode, inclination, argumentOfPericenter),
            OrbitalStateVectors.FromPerifocal(velocity, ascendingNode, inclination, argumentOfPericenter),
            Mass,
            GravitationalConstant);
        var expected = OrbitalStateVectors.FromPerifocal((Eccentricity, 0.0), ascendingNode, inclination, argumentOfPericenter);

        Assert.Equal(expected.X, eccentricity.X, 12);
        Assert.Equal(expected.Y, eccentricity.Y, 12);
        Assert.Equal(expected.Z, eccentricity.Z, 12);
    }

    [Fact]
    public void VanishesOnACircularOrbit()
    {
        double speed = OrbitalVelocity.Circular(Mass, 4.0, GravitationalConstant);

        var eccentricity = EccentricityVector.FromStateVectors((0.0, 4.0), (-speed, 0.0), Mass, GravitationalConstant);

        Assert.Equal(0.0, eccentricity.X, 12);
        Assert.Equal(0.0, eccentricity.Y, 12);
    }
}
