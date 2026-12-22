using SPhysics.CelestialMechanics;
using SPhysics.Gravitation;
using SPhysics.Mechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class RocheLimitTests
{
    [Fact]
    public void RigidFromDensities()
        => Assert.Equal(2.0 * 3.0, RocheLimit.Rigid(3.0, 4.0, 1.0), 12);

    [Fact]
    public void RigidFromMassesMatchesTheDensities()
    {
        // primary of radius 10 and density 2, satellite of radius 1 and density 1: the mass ratio is 2 * 10^3
        double primaryMass = 2.0 * 1000.0;
        double satelliteMass = 1.0;

        Assert.Equal(RocheLimit.Rigid(10.0, 2.0, 1.0), RocheLimit.RigidFromMasses(1.0, primaryMass, satelliteMass), 12);
    }

    [Fact]
    public void TidalPullBalancesTheSurfaceGravityOfASatelliteAtTheRigidLimit()
    {
        const double satelliteRadius = 1.0, primaryMass = 2_000.0, satelliteMass = 1.0, G = 1.0;
        var limit = RocheLimit.RigidFromMasses(satelliteRadius, primaryMass, satelliteMass);

        Assert.Equal(
            -GravitationalIntensity.FromMass(satelliteMass, satelliteRadius, G),
            Acceleration.Tidal(primaryMass, satelliteRadius, limit, G),
            12);
    }

    [Fact]
    public void TidalAccelerationIsTheFirstTermOfTheDifferenceOfThePulls()
    {
        // the Moon on the near side of the Earth: the exact difference and the first term agree to r / d
        const double moonMass = 7.342e22, earthRadius = 6.371e6, distance = 3.844e8, G = GravitationalConstant.Value;
        double exact = (G * moonMass / ((distance - earthRadius) * (distance - earthRadius))) - (G * moonMass / (distance * distance));
        double tidal = Acceleration.Tidal(moonMass, earthRadius, distance, G);

        Assert.Equal(1.1e-6, tidal, 7);
        Assert.Equal(1.0, exact / tidal, 1);
        Assert.InRange((exact / tidal) - 1.0, 0.0, 2.0 * earthRadius / distance);
    }

    [Fact]
    public void FluidLimitOfTheMoonAroundTheEarthIsAboutEighteenThousandKilometers()
    {
        var limit = RocheLimit.Fluid(6371.0, 5513.0, 3344.0);

        Assert.InRange(limit, 18300.0, 18450.0);
    }
}
