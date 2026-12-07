using SMath.Geometry3D;
using SPhysics.Fluids;
using SPhysics.Mechanics;
using SPhysics.Mechanics.Collisions;
using SPhysics.Thermodynamics;
using Xunit;

namespace SPhysics.Tests.Mechanics.Collisions;

/// <summary> Restitution, perfectly inelastic collisions, recoil, heat and the volume of a mass. </summary>
public class ImpactAndHeatTests
{
    private const int Precision = 12;

    [Fact]
    public void ElasticImpactReversesTheNormalVelocity()
    {
        Assert.Equal(-6.0, Restitution.NormalVelocityChange(1.0, -3.0), Precision);
        Assert.Equal(-3.0, Restitution.NormalVelocityChange(0.0, -3.0), Precision);
    }

    [Fact]
    public void ImpulseConservesMomentumAndKeepsTheRestitutionOfTheRelativeSpeed()
    {
        // head-on: body 1 at 4 against body 2 at rest, e = 0.5
        const double mass1 = 2.0, mass2 = 6.0, restitution = 0.5;
        double approach = 0.0 - 4.0;
        double impulse = Restitution.Impulse(restitution, ReducedMass.FromMasses(mass1, mass2), approach);

        double velocity1 = 4.0 + (impulse / mass1);
        double velocity2 = 0.0 - (impulse / mass2);

        Assert.Equal(2.0 * 4.0, (mass1 * velocity1) + (mass2 * velocity2), Precision);
        Assert.Equal(restitution * 4.0, velocity2 - velocity1, Precision);
    }

    [Fact]
    public void RetainedAndAbsorbedSharesMakeTheWholeEnergy()
    {
        Assert.Equal(0.36, Restitution.RetainedEnergyShare(0.6), Precision);
        Assert.Equal(1.0, Restitution.RetainedEnergyShare(0.6) + Restitution.AbsorbedEnergyShare(0.6), Precision);
    }

    [Fact]
    public void AbsorbedShareIsTheEnergyAnImpactLosesInTheFrameOfTheCenterOfMass()
    {
        const double mass1 = 2.0, mass2 = 6.0, restitution = 0.5;
        double impulse = Restitution.Impulse(restitution, ReducedMass.FromMasses(mass1, mass2), -4.0);
        double before = KineticEnergy.Linear(mass1, 4.0);
        double after = KineticEnergy.Linear(mass1, 4.0 + (impulse / mass1)) + KineticEnergy.Linear(mass2, -impulse / mass2);

        Assert.Equal(Restitution.AbsorbedEnergyShare(restitution) * KineticEnergy.Linear(ReducedMass.FromMasses(mass1, mass2), 4.0), before - after, Precision);
    }

    [Fact]
    public void MergedBodyKeepsTheMomentum()
    {
        var velocity = InelasticCollision.MergedVelocity((4.0, 0.0), 1.0, (0.0, 2.0), 3.0);

        Assert.Equal(1.0, velocity.X, Precision);
        Assert.Equal(1.5, velocity.Y, Precision);
    }

    [Fact]
    public void MergingWithAnImmovableBodyKeepsItsVelocity()
    {
        var planar = InelasticCollision.MergedVelocity((4.0, 1.0), 2.0, (0.5, -0.5), double.PositiveInfinity);
        var spatial = InelasticCollision.MergedVelocity((0.5, -0.5, 2.0), double.PositiveInfinity, (4.0, 1.0, 3.0), 2.0);

        Assert.Equal((0.5, -0.5), planar);
        Assert.Equal((0.5, -0.5, 2.0), spatial);
        Assert.Equal(0.0, InelasticCollision.EnergyLoss((4.0, 1.0), 2.0, (4.0, 1.0), double.PositiveInfinity), Precision);
    }

    [Fact]
    public void MergingTwoMasslessBodiesIsUndefined()
        => Assert.True(double.IsNaN(InelasticCollision.MergedVelocity((4.0, 1.0), 0.0, (0.5, -0.5), 0.0).X));

    [Fact]
    public void MergingTurnsTheRelativeMotionIntoHeat()
    {
        (double X, double Y, double Z) velocity1 = (4.0, 0.0, 1.0), velocity2 = (0.0, 2.0, 1.0);
        var merged = InelasticCollision.MergedVelocity(velocity1, 1.0, velocity2, 3.0);
        double before = KineticEnergy.Linear(1.0, velocity1) + KineticEnergy.Linear(3.0, velocity2);

        Assert.Equal(before - KineticEnergy.Linear(4.0, merged), InelasticCollision.EnergyLoss(velocity1, 1.0, velocity2, 3.0), Precision);
    }

    [Fact]
    public void HeadOn1DConservesMomentumAndKeepsTheRestitutionOfTheRelativeSpeed()
    {
        const double mass1 = 2.0, mass2 = 6.0, restitution = 0.5;
        var (velocity1, velocity2) = InelasticCollision.HeadOn1D(mass1, 4.0, mass2, -1.0, restitution);

        Assert.Equal((mass1 * 4.0) + (mass2 * -1.0), (mass1 * velocity1) + (mass2 * velocity2), Precision);
        Assert.Equal(restitution * 5.0, velocity2 - velocity1, Precision);
        Assert.Equal(Impulse.FromMomentum(mass1 * 4.0, mass1 * velocity1), -Impulse.FromMomentum(mass2 * -1.0, mass2 * velocity2), Precision);
    }

    [Theory]
    [InlineData(1.0, 2.0, 1.0, -1.0)]
    [InlineData(1.0, 2.0, 3.0, 0.0)]
    [InlineData(0.0, 0.0, 1.0, -1.0)]
    [InlineData(double.PositiveInfinity, 0.0, 1.0, -1.0)]
    public void HeadOn1DOfRestitutionOneIsElastic(double m1, double v1, double m2, double v2)
    {
        var (elastic1, elastic2) = ElasticCollision.HeadOn1D(m1, v1, m2, v2);
        var (r1, r2) = InelasticCollision.HeadOn1D(m1, v1, m2, v2, 1.0);

        Assert.Equal(elastic1, r1, Precision);
        Assert.Equal(elastic2, r2, Precision);
    }

    [Fact]
    public void HeadOn1DOfRestitutionZeroMerges()
    {
        var (r1, r2) = InelasticCollision.HeadOn1D(1.0, 4.0, 3.0, 0.0, 0.0);
        var merged = InelasticCollision.MergedVelocity((4.0, 0.0), 1.0, (0.0, 0.0), 3.0);

        Assert.Equal(merged.X, r1, Precision);
        Assert.Equal(merged.X, r2, Precision);
    }

    [Fact]
    public void HeadOn1DTakesTheLimitOfAnInfiniteMass()
    {
        // a ball dropped on the ground: the ground keeps still, the ball comes back at e times its speed
        Assert.Equal((0.0, 1.5), InelasticCollision.HeadOn1D(double.PositiveInfinity, 0.0, 2.0, -3.0, 0.5));
        Assert.Equal((1.5, 0.0), InelasticCollision.HeadOn1D(2.0, -3.0, double.PositiveInfinity, 0.0, 0.5));
    }

    [Fact]
    public void HeadOn1DTakesTheLimitOfAZeroMass()
    {
        // the massless body leaves the other undisturbed and separates from it at e times their approach speed
        var (r1, r2) = InelasticCollision.HeadOn1D(0.0, 4.0, 2.0, 1.0, 0.5);

        Assert.Equal(1.0, r2, Precision);
        Assert.Equal(-0.5, r1, Precision);

        var (light1, light2) = InelasticCollision.HeadOn1D(1e-12, 4.0, 2.0, 1.0, 0.5);
        Assert.Equal(r1, light1, 10);
        Assert.Equal(r2, light2, 10);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(double.PositiveInfinity)]
    public void HeadOn1DIsUndefinedForTwoMasslessOrTwoImmovableBodies(double mass)
    {
        var (r1, r2) = InelasticCollision.HeadOn1D(mass, 2.0, mass, -1.0, 0.5);

        Assert.True(double.IsNaN(r1));
        Assert.True(double.IsNaN(r2));
    }

    [Fact]
    public void ImpulseIsTheChangeOfMomentum()
    {
        Assert.Equal(-12.0, Impulse.FromMomentum(initialMomentum: 8.0, finalMomentum: -4.0), Precision);
        Assert.Equal(Impulse.FromForce(3.0, 4.0), Impulse.FromMomentum(1.0, 1.0 + Impulse.FromForce(3.0, 4.0)), Precision);
    }

    [Fact]
    public void CenterOfMassOfTwoPointsLiesOnTheLineBetweenThem()
    {
        var center = CenterOfMass.FromPositions((0.0, 0.0, 0.0), 3.0, (4.0, 8.0, -4.0), 1.0);

        Assert.Equal((1.0, 2.0, -1.0), center);
    }

    [Fact]
    public void VectorKineticEnergyEqualsTheOneOfTheSpeed()
    {
        Assert.Equal(KineticEnergy.Linear(2.0, 5.0), KineticEnergy.Linear(2.0, (3.0, 4.0)), Precision);
    }

    [Fact]
    public void RecoilCarriesTheNegatedMomentum()
    {
        var recoil = Velocity.FromMomentum((-6.0, 3.0), 3.0);

        Assert.Equal((-2.0, 1.0), recoil);
    }

    [Fact]
    public void HeatAndTemperatureChangeAreInverse()
    {
        double heat = Heat.FromTemperatureChange(2.0, 900.0, 10.0);

        Assert.Equal(18000.0, heat, Precision);
        Assert.Equal(10.0, Heat.TemperatureChange(heat, 2.0, 900.0), Precision);
    }

    [Fact]
    public void MeltingIceTakesAsMuchHeatAsWarmingWaterByEightyKelvin()
    {
        // latent heat of fusion of ice 334 kJ/kg, specific heat of water 4.18 kJ/(kg K)
        double melting = Heat.Latent(2.0, 334_000.0);

        Assert.Equal(668_000.0, melting, Precision);
        Assert.Equal(79.9, Heat.TemperatureChange(melting, 2.0, 4_180.0), 1);
    }

    [Fact]
    public void MoleOfIdealGasAtStandardConditionsFillsTwentyTwoLitres()
    {
        // 1 mol at 273.15 K in 22.414 litres is at about one atmosphere
        double pressure = Pressure.IdealGas(1.0, 273.15, 0.022414, AvogadroConstant.Value, BoltzmannConstant.Value);

        Assert.Equal(101_325.0, pressure, 0);
        Assert.Equal(2.0 * pressure, Pressure.IdealGas(1.0, 2.0 * 273.15, 0.022414, AvogadroConstant.Value, BoltzmannConstant.Value), Precision);
    }

    [Fact]
    public void VolumeIsTheInverseOfTheMass()
    {
        Assert.Equal(0.5, Volume.FromMass(Mass.FromVolume(0.5, 3000.0), 3000.0), Precision);
    }

    [Fact]
    public void BallRadiusIsTheInverseOfItsMass()
    {
        double mass = Sphere.Region.Mass.FromDensity(5500.0, 6.371e6);

        Assert.Equal(1.0, Sphere.Region.Radius.FromMass(mass, 5500.0) / 6.371e6, Precision);
    }
}
