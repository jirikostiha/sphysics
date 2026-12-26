using SMath.Geometry2D;
using SMath.Geometry3D;
using SPhysics.Mechanics;
using SPhysics.Thermodynamics;
using Xunit;

namespace SPhysics.Tests.Bodies;

public class Bodies3DTests
{
    private const int Precision = 12;

    [Fact]
    public void BallMassIsTheDensityTimesTheVolume()
    {
        Assert.Equal(4.0 * Math.PI, Sphere.Region.Mass.FromDensity(3.0, 1.0), Precision);
    }

    [Fact]
    public void BallHasTwoFifthsOfTheMassTimesTheSquaredRadius()
    {
        Assert.Equal(8.0, Sphere.Region.MomentOfInertia.FromMass(5.0, 2.0), Precision);
    }

    [Fact]
    public void BallMomentFromTheDensityTakesTheMassOfTheBall()
    {
        Assert.Equal(1.6 * Math.PI, Sphere.Region.MomentOfInertia.FromDensity(3.0, 1.0), Precision);
    }

    [Fact]
    public void BoxHasAMomentAboutEachAxisFromTheOtherTwoEdges()
    {
        var (a, b, c) = Cuboid.Region.MomentOfInertia.FromMass(12.0, 1.0, 2.0, 3.0);

        Assert.Equal(13.0, a, Precision);
        Assert.Equal(10.0, b, Precision);
        Assert.Equal(5.0, c, Precision);
    }

    [Fact]
    public void BoxMassIsTheDensityTimesTheVolume()
    {
        Assert.Equal(12.0, Cuboid.Region.Mass.FromDensity(2.0, 1.0, 2.0, 3.0), Precision);
    }

    [Fact]
    public void BoxMomentFromTheDensityTakesTheMassOfTheBox()
    {
        Assert.Equal((13.0, 10.0, 5.0), Cuboid.Region.MomentOfInertia.FromDensity(2.0, 1.0, 2.0, 3.0));
    }

    [Fact]
    public void CubeMassIsTheDensityTimesTheVolume()
    {
        Assert.Equal(16.0, Cube.Region.Mass.FromDensity(2.0, 2.0), Precision);
    }

    [Fact]
    public void CubeHasASixthOfTheMassTimesTheSquaredEdge()
    {
        Assert.Equal(6.0, Cube.Region.MomentOfInertia.FromMass(9.0, 2.0), Precision);
    }

    [Fact]
    public void CubeMomentFromTheDensityTakesTheMassOfTheCube()
    {
        // 16 * 4 / 6
        Assert.Equal(32.0 / 3.0, Cube.Region.MomentOfInertia.FromDensity(2.0, 2.0), Precision);
    }

    [Fact]
    public void CentralPressureMatchesTheIntegratedHydrostaticEquation()
    {
        const double g = GravitationalConstant.Value;
        const double mass = 5.972e24;
        const double radius = 6.371e6;
        double density = Density.Average(Sphere.Region.Volume.FromRadius(radius), mass);

        // dP/dr = -G m(r) rho / r^2 with m(r) = 4/3 pi rho r^3, so P(0) = 2/3 pi G rho^2 R^2
        double expected = 2.0 / 3.0 * Math.PI * g * density * density * radius * radius;

        Assert.Equal(expected, Sphere.Region.CentralPressure.FromMass(mass, radius, g), expected * 1e-12);
    }

    [Fact]
    public void PressureOfAUniformSphereFallsFromTheCentralOneToZeroAtTheSurface()
    {
        double central = Sphere.Region.CentralPressure.FromMass(3.0, 2.0, 5.0);

        Assert.Equal(central, Sphere.Region.Pressure.FromMass(3.0, 2.0, 0.0, 5.0), Precision);
        Assert.Equal(0.75 * central, Sphere.Region.Pressure.FromMass(3.0, 2.0, 1.0, 5.0), Precision);
        Assert.Equal(0.0, Sphere.Region.Pressure.FromMass(3.0, 2.0, 2.0, 5.0), Precision);
    }

    [Fact]
    public void PressureOfOneLayerFromTheCentreIsThatOfTheUniformSphere()
    {
        double density = Density.Average(Sphere.Region.Volume.FromRadius(2.0), 3.0);

        Assert.Equal(
            Sphere.Region.Pressure.FromMass(3.0, 2.0, 0.7, 5.0),
            Sphere.Region.Pressure.FromDensity(density, 0.0, 0.0, 2.0, 0.7, 5.0),
            Precision);
    }

    /// <summary> Splitting a uniform sphere into a core and a mantle of the same density stacks to the same pressure. </summary>
    [Fact]
    public void PressureOfStackedLayersOfOneDensityIsThatOfTheUniformSphere()
    {
        double density = Density.Average(Sphere.Region.Volume.FromRadius(2.0), 3.0);
        double coreMass = Sphere.Region.Mass.FromDensity(density, 1.0);
        double atBoundary = Sphere.Region.Pressure.FromDensity(density, coreMass, 1.0, 2.0, 1.0, 5.0);

        Assert.Equal(Sphere.Region.Pressure.FromMass(3.0, 2.0, 1.5, 5.0), Sphere.Region.Pressure.FromDensity(density, coreMass, 1.0, 2.0, 1.5, 5.0), Precision);
        Assert.Equal(Sphere.Region.Pressure.FromMass(3.0, 2.0, 0.5, 5.0), atBoundary + Sphere.Region.Pressure.FromDensity(density, 0.0, 0.0, 1.0, 0.5, 5.0), Precision);
    }

    /// <summary> A core of 10 710 kg/m³ under a mantle of 4 488 kg/m³ presses 319 GPa in the centre of the Earth, which has 364. </summary>
    [Fact]
    public void PressureOfADenseCoreUnderALightMantleIsHigherThanOfTheUniformSphere()
    {
        const double g = GravitationalConstant.Value;
        double coreMass = Sphere.Region.Mass.FromDensity(10_710.0, 3.492e6);
        double atBoundary = Sphere.Region.Pressure.FromDensity(4_488.0, coreMass, 3.492e6, 6.371e6, 3.492e6, g);
        double central = atBoundary + Sphere.Region.Pressure.FromDensity(10_710.0, 0.0, 0.0, 3.492e6, 0.0, g);

        Assert.InRange(atBoundary, 1.21e11, 1.25e11);
        Assert.InRange(central, 3.17e11, 3.21e11);
    }

    [Fact]
    public void CentralPressureOfTheEarthIsAbout170Gigapascals()
    {
        var pressure = Sphere.Region.CentralPressure.FromMass(5.972e24, 6.371e6, GravitationalConstant.Value);

        Assert.InRange(pressure, 1.6e11, 1.8e11);
    }

    [Fact]
    public void CentralPressureScalesWithSquaredMass()
    {
        Assert.Equal(4.0 * Sphere.Region.CentralPressure.FromMass(1.0, 1.0, 1.0), Sphere.Region.CentralPressure.FromMass(2.0, 1.0, 1.0), Precision);
    }

    [Fact]
    public void CentralPressureScalesWithInverseFourthPowerOfRadius()
    {
        Assert.Equal(Sphere.Region.CentralPressure.FromMass(1.0, 1.0, 1.0) / 16.0, Sphere.Region.CentralPressure.FromMass(1.0, 2.0, 1.0), Precision);
    }

    [Fact]
    public void GravitationalEnergyHoldsThreeFifthsOfThePointEnergy()
    {
        // -3/5 * G * m^2 / r = -0.6 * 1.5 * 2 * 2 / 4
        Assert.Equal(-0.9, Sphere.Region.GravitationalEnergy.FromMass(mass: 2.0, radius: 4.0, gravitationalConstant: 1.5), Precision);
    }

    [Fact]
    public void GravitationalEnergyGivesTheBindingEnergyOfTheEarth()
    {
        double energy = Sphere.Region.GravitationalEnergy.FromMass(mass: 5.972e24, radius: 6.371e6, gravitationalConstant: GravitationalConstant.Value);

        // About 2.24e32 J for a uniform Earth.
        Assert.Equal(-2.2417e32, energy, tolerance: 0.0001e32);
    }

    [Fact]
    public void EquilibriumTemperatureOfTheEarthIsAbout254Kelvin()
    {
        // solar constant 1361 W/m^2 and the Bond albedo of the Earth 0.306
        var temperature = Sphere.Region.EquilibriumTemperature.FromIrradiance(1361.0, 0.306, ThermalRadiation.StefanBoltzmannConstant);

        Assert.Equal(254.0, temperature, 0);
    }

    [Fact]
    public void EquilibriumTemperatureBalancesTheAbsorbedAndTheRadiatedPower()
    {
        const double radius = 2.0;
        const double irradiance = 50.0;
        const double albedo = 0.3;

        var temperature = Sphere.Region.EquilibriumTemperature.FromIrradiance(irradiance, albedo, 1.0);

        double absorbed = (1.0 - albedo) * irradiance * Math.PI * radius * radius;
        double radiated = Power.FromTemperature(4.0 * Math.PI * radius * radius, temperature, 1.0, 1.0);
        Assert.Equal(absorbed, radiated, 10);
    }

    [Fact]
    public void SinglePrecisionCentralPressureOfTheEarthIsNotOverflowed()
    {
        // the square of the mass of the Earth is beyond the range of a float
        const double gravitationalConstant = 6.6743e-11;

        float pressure = Sphere.Region.CentralPressure.FromMass(5.972e24f, 6.371e6f, (float)gravitationalConstant);
        double expected = Sphere.Region.CentralPressure.FromMass(5.972e24, 6.371e6, gravitationalConstant);

        Assert.Equal(1.0, pressure / expected, 5);
    }

    [Fact]
    public void SinglePrecisionBindingEnergyOfTheEarthIsNotOverflowed()
    {
        const double gravitationalConstant = 6.6743e-11;

        float energy = Sphere.Region.GravitationalEnergy.FromMass(5.972e24f, 6.371e6f, (float)gravitationalConstant);
        double expected = Sphere.Region.GravitationalEnergy.FromMass(5.972e24, 6.371e6, gravitationalConstant);

        Assert.Equal(1.0, energy / expected, 5);
    }

    [Fact]
    public void SinglePrecisionMomentOfTheEarthIsNotOverflowed()
    {
        // the moment, 9.7e37, fits into a float, five times as much does not
        float moment = Sphere.Region.MomentOfInertia.FromMass(5.972e24f, 6.371e6f);

        Assert.Equal(1.0, moment / Sphere.Region.MomentOfInertia.FromMass(5.972e24, 6.371e6), 5);
    }

    [Fact]
    public void MomentsOfIntegersKeepTheMass()
    {
        Assert.Equal((4, 4, 4), Cuboid.Region.MomentOfInertia.FromMass(mass: 6, a: 2, b: 2, c: 2));
        Assert.Equal(4, Cube.Region.MomentOfInertia.FromMass(mass: 6, edgeLength: 2));
        Assert.Equal((10, 8, 4), Ellipsoid.Region.MomentOfInertia.FromMass(mass: 4, r1: 1, r2: 2, r3: 3));
    }

    // m * r^2 of a planet nears the largest float, so its multiples in the formulas leave it
    [Fact]
    public void MomentsOfAPlanetFitAFloat()
    {
        const float m = 9e24f, r = 6.37e6f;
        const double md = m, rd = r;

        AssertMoment(Sphere.Region.MomentOfInertia.FromMass(md, rd), Sphere.Region.MomentOfInertia.FromMass(m, r));
        AssertMoment(Circle.Region.MomentOfInertia.FromMass(md, rd), Circle.Region.MomentOfInertia.FromMass(m, r));
        AssertMoment(Ellipse.Region.MomentOfInertia.FromMass(md, rd, rd), Ellipse.Region.MomentOfInertia.FromMass(m, r, r));
        AssertMoment(Rectangle.Region.MomentOfInertia.FromMass(md, rd, rd), Rectangle.Region.MomentOfInertia.FromMass(m, r, r));
        AssertMoment(Triangle.Region.MomentOfInertia.FromMass(md, rd, rd, rd), Triangle.Region.MomentOfInertia.FromMass(m, r, r, r));
        AssertMoment(Cuboid.Region.MomentOfInertia.FromMass(md, rd, rd, rd).A, Cuboid.Region.MomentOfInertia.FromMass(m, r, r, r).A);
        AssertMoment(Ellipsoid.Region.MomentOfInertia.FromMass(md, rd, rd, rd).R1, Ellipsoid.Region.MomentOfInertia.FromMass(m, r, r, r).R1);
        AssertMoment(Cylinder.Region.MomentOfInertia.FromMass(md, rd, rd).Transverse, Cylinder.Region.MomentOfInertia.FromMass(m, r, r).Transverse);
        AssertMoment(Cone.Region.MomentOfInertia.FromMass(md, rd, rd).Transverse, Cone.Region.MomentOfInertia.FromMass(m, r, r).Transverse);
        AssertMoment(Torus.Region.MomentOfInertia.FromMass(md, rd, rd / 4).Diametral, Torus.Region.MomentOfInertia.FromMass(m, r, r / 4).Diametral);

        static void AssertMoment(double expected, float actual) => Assert.Equal(expected, actual, expected * 1e-6);
    }
}
