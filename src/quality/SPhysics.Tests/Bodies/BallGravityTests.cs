using SMath.Geometry3D;
using SPhysics.CelestialMechanics;
using SPhysics.Gravitation;
using Xunit;

namespace SPhysics.Tests.Bodies;

/// <summary> Gravitational field of a uniform ball, inside it and around it. </summary>
public class BallGravityTests
{
    private const int Precision = 12;

    [Fact]
    public void SurfaceGravityIsTheMagnitudeOfTheIntensityOnTheSurface()
    {
        Assert.Equal(-Sphere.Region.GravitationalIntensity.FromMass(8.0, 2.0, 2.0, 3.0), Sphere.Region.SurfaceGravity.FromMass(8.0, 2.0, 3.0), Precision);
    }

    [Fact]
    public void EscapeVelocityOfABallIsThatOfAPointMassAtTheRadius()
    {
        Assert.Equal(EscapeVelocity.FromMass(8.0, 2.0, 3.0), Sphere.Region.EscapeVelocity.FromMass(8.0, 2.0, 3.0), Precision);
    }

    [Fact]
    public void IntensityOutsideIsThatOfAPointMass()
    {
        Assert.Equal(GravitationalIntensity.FromMass(8.0, 4.0, 2.0), Sphere.Region.GravitationalIntensity.FromMass(8.0, 2.0, 4.0, 2.0), Precision);
    }

    [Fact]
    public void IntensityInsideGrowsLinearlyFromTheCentre()
    {
        // only the mass within half the radius, an eighth, attracts at half the radius
        double surface = Sphere.Region.GravitationalIntensity.FromMass(8.0, 2.0, 2.0, 1.0);
        double half = Sphere.Region.GravitationalIntensity.FromMass(8.0, 2.0, 1.0, 1.0);

        Assert.Equal(0.0, Sphere.Region.GravitationalIntensity.FromMass(8.0, 2.0, 0.0, 1.0), Precision);
        Assert.Equal(surface / 2.0, half, Precision);
        Assert.Equal(GravitationalIntensity.FromMass(1.0, 1.0, 1.0), half, Precision);
    }

    [Fact]
    public void IntensityIsContinuousAtTheSurface()
    {
        double inside = Sphere.Region.GravitationalIntensity.FromMass(5.0, 3.0, 3.0 - 1e-9, 1.0);
        double outside = Sphere.Region.GravitationalIntensity.FromMass(5.0, 3.0, 3.0, 1.0);

        Assert.Equal(outside, inside, 8);
    }

    [Fact]
    public void PotentialOutsideIsThatOfAPointMass()
    {
        Assert.Equal(GravitationalPotential.FromMass(8.0, 4.0, 2.0), Sphere.Region.GravitationalPotential.FromMass(8.0, 2.0, 4.0, 2.0), Precision);
    }

    [Fact]
    public void PotentialAtTheCentreIsOneAndAHalfTimesThatOnTheSurface()
    {
        double surface = Sphere.Region.GravitationalPotential.FromMass(6.0, 2.0, 2.0, 1.0);

        Assert.Equal(1.5 * surface, Sphere.Region.GravitationalPotential.FromMass(6.0, 2.0, 0.0, 1.0), Precision);
    }

    [Fact]
    public void PotentialIsContinuousAtTheSurface()
    {
        double inside = Sphere.Region.GravitationalPotential.FromMass(5.0, 3.0, 3.0 - 1e-9, 1.0);
        double outside = Sphere.Region.GravitationalPotential.FromMass(5.0, 3.0, 3.0, 1.0);

        Assert.Equal(outside, inside, 8);
    }

    [Fact]
    public void SchwarzschildRadiusOfTheSunIsAboutThreeKilometres()
    {
        var radius = Sphere.Region.Radius.Schwarzschild(1.989e30, GravitationalConstant.Value, SpeedOfLight.Value);

        Assert.InRange(radius, 2.95e3, 2.96e3);
    }

    [Fact]
    public void EscapeVelocityAtTheSchwarzschildRadiusIsTheSpeedOfLight()
    {
        const double mass = 5.972e24;
        var radius = Sphere.Region.Radius.Schwarzschild(mass, GravitationalConstant.Value, SpeedOfLight.Value);

        Assert.Equal(1.0, EscapeVelocity.FromMass(mass, radius, GravitationalConstant.Value) / SpeedOfLight.Value, Precision);
    }

    [Fact]
    public void IntensityInsideIsTheSlopeOfThePotential()
    {
        // g = -dphi/dr, checked by a central difference halfway to the surface
        const double step = 1e-6;
        double above = Sphere.Region.GravitationalPotential.FromMass(5.0, 3.0, 1.5 + step, 1.0);
        double below = Sphere.Region.GravitationalPotential.FromMass(5.0, 3.0, 1.5 - step, 1.0);

        Assert.Equal(-(above - below) / (2 * step), Sphere.Region.GravitationalIntensity.FromMass(5.0, 3.0, 1.5, 1.0), 6);
    }

    // G * m * R^2 of Betelgeuse is 1.9e45 and leaves float
    [Fact]
    public void PotentialInsideAGiantStarFitsAFloat()
    {
        double expected = Sphere.Region.GravitationalPotential.FromMass(3.3e31, 5.3e11, 2.6e11, GravitationalConstant.Value);

        Assert.Equal(expected, Sphere.Region.GravitationalPotential.FromMass(3.3e31f, 5.3e11f, 2.6e11f, (float)GravitationalConstant.Value), -expected * 1e-6);
    }

    [Fact]
    public void SelfEnergyOfIntegersIsNotZero()
        => Assert.Equal(-30, Sphere.Region.GravitationalEnergy.FromMass(mass: 10, radius: 2, gravitationalConstant: 1));
}
