using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class SphereOfInfluenceTests
{
    [Fact]
    public void RadiusOfTheEarthIsAboutNineHundredThousandKilometers()
    {
        var radius = SphereOfInfluence.FromMasses(5.972e24, 1.989e30, 1.496e11);

        Assert.InRange(radius, 9.2e8, 9.3e8);
    }

    [Fact]
    public void RadiusScalesWithTheTwoFifthsPowerOfTheMassRatio()
    {
        // (1 / 32)^(2/5) = 1 / 4
        Assert.Equal(10.0, SphereOfInfluence.FromMasses(1.0, 32.0, 40.0), 12);
        Assert.Equal(2.5, SphereOfInfluence.FromMasses(1.0, 1024.0, 40.0), 12);
    }

    [Fact]
    public void IsSmallerThanTheHillSphereOfALightBody()
    {
        const double earthMass = 5.972e24, sunMass = 1.989e30, astronomicalUnit = 1.496e11;

        Assert.True(SphereOfInfluence.FromMasses(earthMass, sunMass, astronomicalUnit) < HillSphere.FromMasses(earthMass, sunMass, astronomicalUnit));
    }

    [Fact]
    public void WorksInSinglePrecision()
        => Assert.Equal(10f, SphereOfInfluence.FromMasses(1f, 32f, 40f), 4);
}
