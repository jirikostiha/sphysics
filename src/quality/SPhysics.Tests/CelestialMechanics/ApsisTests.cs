using SPhysics.CelestialMechanics;
using SPhysics.Gravitation;
using SPhysics.Mechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class ApsisTests
{
    [Fact]
    public void ApsidesOfAnEllipseSpanItsMajorAxis()
    {
        Assert.Equal(2.0, Apsis.Pericenter(5.0, 0.6), 12);
        Assert.Equal(8.0, Apsis.Apocenter(5.0, 0.6), 12);
    }

    [Fact]
    public void CircleHasBothApsidesAtItsRadius()
    {
        Assert.Equal(5.0, Apsis.Pericenter(5.0, 0.0));
        Assert.Equal(5.0, Apsis.Apocenter(5.0, 0.0));
    }

    [Theory]
    [InlineData(5.0, 0.0)]
    [InlineData(5.0, 0.6)]
    [InlineData(1.496e11, 0.0167)]
    public void ApsidesGiveBackTheAxisAndTheEccentricity(double semiMajorAxis, double eccentricity)
    {
        var pericenter = Apsis.Pericenter(semiMajorAxis, eccentricity);
        var apocenter = Apsis.Apocenter(semiMajorAxis, eccentricity);

        Assert.Equal(semiMajorAxis, SemiMajorAxis.FromApses(pericenter, apocenter), 12);
        Assert.Equal(eccentricity, OrbitalEccentricity.FromApses(pericenter, apocenter), 12);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.6)]
    public void EccentricityFromTheOrbitalEnergyMatchesTheApsides(double eccentricity)
    {
        // two bodies at the pericenter of their relative orbit, where the velocity is perpendicular to the radius
        const double mass1 = 3.0, mass2 = 2.0, semiMajorAxis = 5.0, G = 1.5;
        double reducedMass = ReducedMass.FromMasses(mass1, mass2);
        double pericenter = Apsis.Pericenter(semiMajorAxis, eccentricity);
        double speed = OrbitalVelocity.VisViva(mass1 + mass2, pericenter, semiMajorAxis, G);

        double energy = KineticEnergy.Linear(reducedMass, speed) + GravitationalEnergy.FromMasses(mass1, mass2, pericenter, G);
        double angularMomentum = reducedMass * pericenter * speed;

        Assert.Equal(eccentricity, OrbitalEccentricity.FromOrbitalEnergy(reducedMass, energy, angularMomentum, G * mass1 * mass2), 7);
    }

    [Fact]
    public void EccentricityOfAnOrbitTouchingTheFocusIsOne()
        => Assert.Equal(1.0, OrbitalEccentricity.FromApses(0.0, 4.0), 12);

    [Fact]
    public void PericenterOfAHyperbolaIsPositive()
        => Assert.Equal(2.0, Apsis.Pericenter(-2.0, 2.0), 12);

    [Fact]
    public void EccentricityFromOrbitalEnergyFitsFloat()
    {
        const double sun = 1.989e30, earth = 5.972e24, pericenter = 1.471e11, speed = 3.029e4;
        double reducedMass = ReducedMass.FromMasses(sun, earth);
        double energy = KineticEnergy.Linear(reducedMass, speed) + GravitationalEnergy.FromMasses(sun, earth, pericenter);
        double momentum = 1e-9 * reducedMass * speed * pericenter; // a lighter pair with the same shape of the orbit fits float
        double alpha = 1e-9 * GravitationalConstant.Value * sun * earth;

        Assert.Equal(
            OrbitalEccentricity.FromOrbitalEnergy(1e-9 * reducedMass, 1e-9 * energy, momentum, alpha),
            OrbitalEccentricity.FromOrbitalEnergy((float)(1e-9 * reducedMass), (float)(1e-9 * energy), (float)momentum, (float)alpha),
            4);
    }
}
