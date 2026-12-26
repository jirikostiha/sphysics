using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class OrbitGeometryTests
{
    // ellipse with a = 5 and e = 0.6: pericenter 2, apocenter 8, semi-latus rectum 3.2
    private const double SemiMajorAxis = 5.0;
    private const double Eccentricity = 0.6;
    private const double Mass = 3.0;
    private const double GravitationalConstant = 2.0;

    [Theory]
    [InlineData(5.0, 0.6, 3.2)]
    [InlineData(4.0, 0.0, 4.0)]
    [InlineData(-2.0, 2.0, 6.0)]
    public void SemiLatusRectumAgreesFromTheAxisAndFromTheAngularMomentum(double semiMajorAxis, double eccentricity, double expected)
    {
        // h = r_p * v_p, the velocity is perpendicular to the radius at the pericenter
        double momentum = Apsis.Pericenter(semiMajorAxis, eccentricity)
            * OrbitalVelocity.Pericenter(Mass, semiMajorAxis, eccentricity, GravitationalConstant);

        Assert.Equal(expected, SemiLatusRectum.FromSemiMajorAxis(semiMajorAxis, eccentricity), 12);
        Assert.Equal(expected, SemiLatusRectum.FromSpecificAngularMomentum(Mass, momentum, GravitationalConstant), 12);
    }

    [Fact]
    public void RadiusReachesTheApsidesAndTheSemiLatusRectum()
    {
        double semiLatusRectum = SemiLatusRectum.FromSemiMajorAxis(SemiMajorAxis, Eccentricity);

        Assert.Equal(Apsis.Pericenter(SemiMajorAxis, Eccentricity), OrbitalRadius.FromTrueAnomaly(semiLatusRectum, Eccentricity, 0.0), 12);
        Assert.Equal(Apsis.Apocenter(SemiMajorAxis, Eccentricity), OrbitalRadius.FromTrueAnomaly(semiLatusRectum, Eccentricity, Math.PI), 12);
        Assert.Equal(semiLatusRectum, OrbitalRadius.FromTrueAnomaly(semiLatusRectum, Eccentricity, Math.PI / 2.0), 12);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(1.2)]
    [InlineData(-2.5)]
    [InlineData(Math.PI)]
    public void RadiusAgreesFromTheTrueAndTheEccentricAnomaly(double eccentricAnomaly)
    {
        double semiLatusRectum = SemiLatusRectum.FromSemiMajorAxis(SemiMajorAxis, Eccentricity);
        double trueAnomaly = TrueAnomaly.FromEccentricAnomaly(eccentricAnomaly, Eccentricity);

        Assert.Equal(
            OrbitalRadius.FromEccentricAnomaly(SemiMajorAxis, Eccentricity, eccentricAnomaly),
            OrbitalRadius.FromTrueAnomaly(semiLatusRectum, Eccentricity, trueAnomaly),
            12);
    }

    [Theory]
    [InlineData(5.0, 0.6)]
    [InlineData(4.0, 0.0)]
    [InlineData(-2.0, 2.0)]
    public void PericenterSpeedMatchesVisViva(double semiMajorAxis, double eccentricity)
        => Assert.Equal(
            OrbitalVelocity.VisViva(Mass, Apsis.Pericenter(semiMajorAxis, eccentricity), semiMajorAxis, GravitationalConstant),
            OrbitalVelocity.Pericenter(Mass, semiMajorAxis, eccentricity, GravitationalConstant),
            12);

    [Theory]
    [InlineData(5.0, 0.6)]
    [InlineData(4.0, 0.0)]
    public void ApocenterSpeedMatchesVisViva(double semiMajorAxis, double eccentricity)
        => Assert.Equal(
            OrbitalVelocity.VisViva(Mass, Apsis.Apocenter(semiMajorAxis, eccentricity), semiMajorAxis, GravitationalConstant),
            OrbitalVelocity.Apocenter(Mass, semiMajorAxis, eccentricity, GravitationalConstant),
            12);

    [Theory]
    [InlineData(0.0)]
    [InlineData(1.0)]
    [InlineData(-2.0)]
    [InlineData(2.8)]
    public void VelocityComponentsMatchThePerifocalVelocity(double eccentricAnomaly)
    {
        double semiLatusRectum = SemiLatusRectum.FromSemiMajorAxis(SemiMajorAxis, Eccentricity);
        double trueAnomaly = TrueAnomaly.FromEccentricAnomaly(eccentricAnomaly, Eccentricity);
        var position = OrbitalStateVectors.FromEccentricAnomaly(SemiMajorAxis, Eccentricity, eccentricAnomaly);
        var velocity = OrbitalVelocity.FromEccentricAnomaly(SemiMajorAxis, Eccentricity, eccentricAnomaly, Mass, GravitationalConstant);
        double distance = Math.Sqrt(position.X * position.X + position.Y * position.Y);

        double radial = OrbitalVelocity.Radial(Mass, semiLatusRectum, Eccentricity, trueAnomaly, GravitationalConstant);
        double transverse = OrbitalVelocity.Transverse(Mass, semiLatusRectum, Eccentricity, trueAnomaly, GravitationalConstant);

        Assert.Equal((position.X * velocity.X + position.Y * velocity.Y) / distance, radial, 12);
        Assert.Equal((position.X * velocity.Y - position.Y * velocity.X) / distance, transverse, 12);
        Assert.Equal(Math.Atan2(radial, transverse), FlightPathAngle.FromTrueAnomaly(Eccentricity, trueAnomaly), 12);
    }

    [Theory]
    [InlineData(Eccentricity, 0.0)]
    [InlineData(Eccentricity, Math.PI)]
    [InlineData(0.0, 1.3)]
    public void FlightPathAngleIsZeroAtTheApsidesAndOnACircle(double eccentricity, double trueAnomaly)
        => Assert.Equal(0.0, FlightPathAngle.FromTrueAnomaly(eccentricity, trueAnomaly), 12);

    [Fact]
    public void FlightPathAngleIsOddInTheTrueAnomaly()
    {
        // positive while the body recedes after the pericenter, mirrored while it approaches
        double receding = FlightPathAngle.FromTrueAnomaly(Eccentricity, 1.0);

        Assert.Equal(Math.Atan(Eccentricity * Math.Sin(1.0) / (1.0 + Eccentricity * Math.Cos(1.0))), receding, 12);
        Assert.Equal(-receding, FlightPathAngle.FromTrueAnomaly(Eccentricity, -1.0), 12);
    }

    // h^2 of the star S2 around the center of the Galaxy is 1.9e40 and leaves float
    [Fact]
    public void SemiLatusRectumOfAnOrbitAroundAGalacticCenterFitsAFloat()
    {
        double expected = SemiLatusRectum.FromSpecificAngularMomentum(8.5e36, 1.4e20, SPhysics.GravitationalConstant.Value);

        Assert.Equal(expected, SemiLatusRectum.FromSpecificAngularMomentum(8.5e36f, 1.4e20f, (float)SPhysics.GravitationalConstant.Value), expected * 1e-6);
    }

    [Fact]
    public void PhotonSphereOfIntegersIsNotTruncated()
        => Assert.Equal(12, OrbitalRadius.PhotonSphere(mass: 4, gravitationalConstant: 1, speedOfLight: 1));
}
