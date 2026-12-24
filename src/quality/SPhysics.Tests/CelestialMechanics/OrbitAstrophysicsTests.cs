using SMath.Geometry3D;
using SPhysics.CelestialMechanics;
using SPhysics.Mechanics;
using SPhysics.Radiation;
using SPhysics.Thermodynamics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class OrbitAstrophysicsTests
{
    [Fact]
    public void EquilibriumTemperatureOfTheEarthFromTheSunIsAbout254Kelvin()
    {
        // effective temperature of the Sun 5772 K, its radius 6.957e8 m, 1 au and the Bond albedo of the Earth 0.306
        double temperature = Sphere.Region.EquilibriumTemperature.FromStellarTemperature(5772.0, 6.957e8, 1.495978707e11, 0.306);

        Assert.Equal(254.0, temperature, 0);
    }

    [Theory]
    [InlineData(5772.0, 6.957e8, 1.5e11, 0.3)]
    [InlineData(3000.0, 1.0e8, 2.0e9, 0.0)]
    public void EquilibriumTemperatureFromTheStarMatchesTheIrradiance(double starTemperature, double starRadius, double distance, double albedo)
    {
        double power = Power.FromTemperature(Sphere.Surface.Area.FromRadius(starRadius), starTemperature, 1.0, ThermalRadiation.StefanBoltzmannConstant);
        double irradiance = Irradiance.FromPower(power, distance);

        Assert.Equal(
            Sphere.Region.EquilibriumTemperature.FromIrradiance(irradiance, albedo, ThermalRadiation.StefanBoltzmannConstant),
            Sphere.Region.EquilibriumTemperature.FromStellarTemperature(starTemperature, starRadius, distance, albedo),
            9);
    }

    [Fact]
    public void LoveNumberOfAFluidBallIsOneAndAHalf()
        => Assert.Equal(1.5, Sphere.Region.LoveNumber.FromRigidity(0.0, 3000.0, 1.0e6, GravitationalConstant.Value), 12);

    [Fact]
    public void LoveNumberOfTheMoonAsAUniformRockyBallIsAboutFiveHundredths()
    {
        // density 3344 kg/m^3, radius 1737.4 km, rigidity of rock 3e10 Pa: surface gravity 1.624 m/s^2,
        // 1.5 / (1 + 19 * 3e10 / (2 * 3344 * 1.624 * 1.7374e6)) = 0.048
        double loveNumber = Sphere.Region.LoveNumber.FromRigidity(3.0e10, 3344.0, 1.7374e6, GravitationalConstant.Value);

        Assert.Equal(0.048, loveNumber, 3);
    }

    [Fact]
    public void TidalLockingTimeFollowsTheFormulaOfGladman()
    {
        const double spinRate = 2.0, semiMajorAxis = 10.0, momentOfInertia = 3.0, q = 100.0, k2 = 0.5, radius = 2.0, primaryMass = 7.0, g = 1.5;

        double expected = spinRate * Math.Pow(semiMajorAxis, 6) * momentOfInertia * q / (3.0 * g * primaryMass * primaryMass * k2 * Math.Pow(radius, 5));

        Assert.Equal(expected, TidalLockingTime.FromSpinRate(spinRate, semiMajorAxis, momentOfInertia, q, k2, radius, primaryMass, g), 6);
    }

    [Fact]
    public void TidalLockingTimeOfAMoonFitsIntoAFloat()
    {
        // the sixth power of the distance of the Moon, 3.2e51 m^6, and the squared mass of the Earth overflow a float
        double time = TidalLockingTime.FromSpinRate(1.45e-4, 3.844e8, 8.7e34, 100.0, 0.03, 1.7374e6, 5.972e24, GravitationalConstant.Value);
        float single = TidalLockingTime.FromSpinRate(1.45e-4f, 3.844e8f, 8.7e34f, 100f, 0.03f, 1.7374e6f, 5.972e24f, (float)GravitationalConstant.Value);

        Assert.Equal(1.0, single / time, 5);
    }

    [Theory]
    [InlineData(3.0, 0.0)]
    [InlineData(2.0, 0.5)]
    public void MassFunctionFromTheRadialVelocityMatchesTheMasses(double companionMass, double eccentricity)
    {
        // a binary seen edge on: the radial velocity amplitude of the observed body is its orbital speed along the line of sight
        const double observedMass = 1.0, semiMajorAxis = 4.0, g = 1.0;
        double period = OrbitalPeriod.FromSemiMajorAxis(observedMass, companionMass, semiMajorAxis, g);
        double observedAxis = semiMajorAxis * companionMass / (observedMass + companionMass);
        double amplitude = 2.0 * Math.PI * observedAxis / (period * Math.Sqrt(1.0 - eccentricity * eccentricity));

        Assert.Equal(
            MassFunction.FromMasses(observedMass, companionMass, Math.PI / 2.0),
            MassFunction.FromRadialVelocity(period, amplitude, eccentricity, g),
            12);
    }

    [Fact]
    public void MassFunctionOfAHeavyCompanionApproachesItsProjectedMass()
        => Assert.Equal(1.0, MassFunction.FromMasses(1.0, 1.0e6, 0.7) / (1.0e6 * Math.Pow(Math.Sin(0.7), 3)), 5);

    [Fact]
    public void InnermostStableOrbitOfTenSunsIsAboutNinetyKilometres()
    {
        // 6 * G * M / c^2 = 88.6 km for ten solar masses
        Assert.Equal(88.6e3, OrbitalRadius.InnermostStable(1.989e31, GravitationalConstant.Value, SpeedOfLight.Value), tolerance: 0.1e3);
    }

    [Fact]
    public void PhotonSphereLiesHalfwayToTheInnermostStableOrbit()
    {
        // 1.5 and 3 Schwarzschild radii
        const double mass = 1.989e31;

        Assert.Equal(
            OrbitalRadius.InnermostStable(mass, GravitationalConstant.Value, SpeedOfLight.Value) / 2.0,
            OrbitalRadius.PhotonSphere(mass, GravitationalConstant.Value, SpeedOfLight.Value),
            6);
    }

    [Fact]
    public void SinglePrecisionMassFunctionOfTheSunAndJupiterIsNotOverflowed()
    {
        // the cube of the mass of Jupiter and the squared mass of the Sun are beyond the range of a float
        float single = MassFunction.FromMasses(1.98847e30f, 1.898e27f, 1.2f);
        double expected = MassFunction.FromMasses(1.98847e30, 1.898e27, 1.2);

        Assert.Equal(1.0, single / expected, 5);
    }
}
