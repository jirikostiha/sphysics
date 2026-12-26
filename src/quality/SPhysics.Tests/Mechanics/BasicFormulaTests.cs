using SPhysics.Fluids;
using SPhysics.Mechanics;
using SPhysics.Radiation;
using Xunit;

namespace SPhysics.Tests.Mechanics;

public class BasicFormulaTests
{
    [Fact]
    public void AccelerationFormulas()
    {
        Assert.Equal(5.0, Acceleration.FromVelocityChange(velocityChange: 10.0, time: 2.0), 10);
        Assert.Equal(2.5, Acceleration.FromForce(force: 10.0, mass: 4.0), 10);
    }

    [Fact]
    public void NewtonsSecondLawRoundTrips()
    {
        var force = Force.FromAcceleration(mass: 4.0, acceleration: 2.5);

        Assert.Equal(10.0, force, 10);
        Assert.Equal(2.5, Acceleration.FromForce(force, 4.0), 10);
        Assert.Equal(4.0, Mass.FromForce(force, 2.5), 10);
    }

    [Fact]
    public void CentripetalForceIsMassTimesCentripetalAcceleration()
    {
        Assert.Equal(18.0, Force.Centripetal(mass: 2.0, velocity: 3.0, radius: 1.0), 10);
        Assert.Equal(2.0, Mass.FromForce(Force.Centripetal(2.0, 3.0, 1.5), Acceleration.Centripetal(3.0, 1.5)), 10);
    }

    [Fact]
    public void ElasticForceRestoresAndDoesTheWorkOfElasticEnergy()
    {
        Assert.Equal(-6.0, Force.Elastic(springConstant: 3.0, displacement: 2.0), 10);
        Assert.Equal(6.0, Force.Elastic(springConstant: 3.0, displacement: -2.0), 10);

        // The force is minus the derivative of the energy
        const double k = 3.0, x = 2.0, h = 1e-6;
        var slope = (PotentialEnergy.Elastic(k, x + h) - PotentialEnergy.Elastic(k, x - h)) / (2 * h);
        Assert.Equal(-slope, Force.Elastic(k, x), 6);
    }

    [Fact]
    public void FrictionForcesScaleTheNormalForce()
    {
        Assert.Equal(6.0, FrictionForce.Static(normalForce: 10.0, staticFrictionCoefficient: 0.6), 10);
        Assert.Equal(4.0, FrictionForce.Kinetic(normalForce: 10.0, kineticFrictionCoefficient: 0.4), 10);
        Assert.Equal(0.1, FrictionForce.Rolling(normalForce: 10.0, rollingFrictionCoefficient: 0.01), 10);
    }

    [Fact]
    public void VelocityAndDistanceFormulas()
    {
        Assert.Equal(2.5, Velocity.Average(distance: 10.0, time: 4.0), 10);
        Assert.Equal(2.5, Velocity.FromMomentum(momentum: 10.0, mass: 4.0), 10);
        Assert.Equal(3.0, Velocity.FromKineticEnergy(kineticEnergy: 18.0, mass: 4.0), 10);
        Assert.Equal(12.0, Distance.FromVelocity(velocity: 3.0, time: 4.0), 10);
    }

    [Fact]
    public void UniformlyAcceleratedMotion()
    {
        Assert.Equal(32.0, Distance.FromAcceleration(initialVelocity: 3.0, acceleration: 2.5, time: 4.0), 10);
        Assert.Equal(Distance.FromVelocity(3.0, 4.0), Distance.FromAcceleration(3.0, 0.0, 4.0), 10);

        // The speed reached over the distance equals the one reached over the time
        const double v0 = 3.0, a = 2.5, t = 4.0;
        var distance = Distance.FromAcceleration(v0, a, t);
        Assert.Equal(v0 + Velocity.FromAcceleration(a, t), Velocity.FromDistance(v0, a, distance), 10);
    }

    [Fact]
    public void FromDistanceGivesNaNWhenTheBodyStopsBefore()
    {
        Assert.Equal(0.0, Velocity.FromDistance(initialVelocity: 4.0, acceleration: -2.0, distance: 4.0), 10);
        Assert.True(double.IsNaN(Velocity.FromDistance(initialVelocity: 4.0, acceleration: -2.0, distance: 5.0)));
    }

    [Fact]
    public void RollingKineticEnergyAddsSpinToLinear()
    {
        // A solid ball rolling carries 7/10 * m * v^2
        const double mass = 2.0, velocity = 3.0, radius = 0.5;
        var inertia = SMath.Geometry3D.Sphere.Region.MomentOfInertia.FromMass(mass, radius);

        Assert.Equal(0.7 * mass * velocity * velocity, KineticEnergy.Rolling(mass, velocity, inertia, radius), 10);
        Assert.Equal(KineticEnergy.Linear(mass, velocity), KineticEnergy.Rolling(mass, velocity, 0.0, radius), 10);
    }

    [Fact]
    public void RetainedUnderLinearDragDecaysExponentially()
    {
        // b / m = 0.5 per second: after 2 s the body keeps e^-1 of its velocity
        Assert.Equal(Math.Exp(-1.0), Velocity.RetainedUnderLinearDrag(dragCoefficient: 2.0, mass: 4.0, time: 2.0), 12);
        Assert.Equal(1.0, Velocity.RetainedUnderLinearDrag(dragCoefficient: 2.0, mass: 4.0, time: 0.0), 12);
        Assert.Equal(1.0, Velocity.RetainedUnderLinearDrag(dragCoefficient: 0.0, mass: 4.0, time: 2.0), 12);
    }

    [Fact]
    public void RetainedUnderLinearDragOverTwoStepsEqualsOneOverTheirSum()
    {
        double twoSteps = Velocity.RetainedUnderLinearDrag(3.0, 5.0, 0.7) * Velocity.RetainedUnderLinearDrag(3.0, 5.0, 1.3);

        Assert.Equal(Velocity.RetainedUnderLinearDrag(3.0, 5.0, 2.0), twoSteps, 12);
    }

    [Fact]
    public void KineticEnergyAndSpeedRoundTrip()
    {
        var energy = KineticEnergy.Linear(mass: 7.35e22, velocity: 1.022e3);

        Assert.Equal(1.022e3, Velocity.FromKineticEnergy(energy, 7.35e22), 9);
    }

    [Fact]
    public void ReducedMassFormulas()
    {
        Assert.Equal(2.4, ReducedMass.FromMasses(mass1: 4.0, mass2: 6.0), 10);

        // A body much heavier than its partner leaves the partner's own mass.
        Assert.Equal(1.0, ReducedMass.FromMasses(mass1: 1.0, mass2: 1e15), 10);
    }

    [Theory]
    [InlineData(0.0, 3.0, 0.0)]                                          // a massless body has no relative inertia
    [InlineData(3.0, 0.0, 0.0)]
    [InlineData(0.0, 0.0, 0.0)]                                          // never more than the lighter mass
    [InlineData(double.PositiveInfinity, 3.0, 3.0)]                      // an immovable body leaves the other mass
    [InlineData(3.0, double.PositiveInfinity, 3.0)]
    [InlineData(double.PositiveInfinity, double.PositiveInfinity, double.PositiveInfinity)]
    public void ReducedMassTakesTheLimitsOfZeroAndInfiniteMass(double mass1, double mass2, double expected)
    {
        Assert.Equal(expected, ReducedMass.FromMasses(mass1, mass2));
    }

    [Fact]
    public void MomentumAndImpulseFormulas()
    {
        Assert.Equal(2.5, Force.FromMomentum(momentumChange: 10.0, time: 4.0), 10);
        Assert.Equal(12.0, Impulse.FromForce(force: 3.0, time: 4.0), 10);
    }

    [Fact]
    public void PowerAndPressureFormulas()
    {
        Assert.Equal(2.5, Power.FromWork(work: 10.0, time: 4.0), 10);
        Assert.Equal(12.0, Power.FromForce(force: 3.0, velocity: 4.0), 10);
        Assert.Equal(2.5, Pressure.FromForce(force: 10.0, area: 4.0), 10);
        Assert.Equal(2.5, AbsorbedDose.FromEnergy(energy: 10.0, mass: 4.0), 10);
    }

    [Fact]
    public void KineticEnergyFromMomentumMatchesLinearForm()
    {
        const double mass = 3.0;
        const double velocity = 4.0;
        var momentum = Momentum.FromVelocity(mass, velocity);

        Assert.Equal(KineticEnergy.Linear(mass, velocity), KineticEnergy.FromMomentum(momentum, mass), 10);
        Assert.Equal(24.0, KineticEnergy.FromMomentum(momentum, mass), 10);
    }

    [Fact]
    public void PeriodAndFrequencyAreInverses()
    {
        Assert.Equal(0.25, Time.FromFrequency(4.0), 10);
        Assert.Equal(4.0, Frequency.FromPeriod(Time.FromFrequency(4.0)), 10);
    }

    [Fact]
    public void AngularVelocityFrequencyConversions()
    {
        var full = 2 * System.Math.PI;

        Assert.Equal(full, AngularVelocity.FromFrequency(1.0), 10);
        Assert.Equal(System.Math.PI, AngularVelocity.FromPeriod(2.0), 10);
        Assert.Equal(1.0, Frequency.FromAngularVelocity(full), 10);
    }

    [Fact]
    public void HarmonicOscillatorFrequencies()
    {
        // k / m = 4 pi^2 and g / L = 4 pi^2 oscillate once a second
        var fourPiSquared = 4 * Math.PI * Math.PI;

        Assert.Equal(1.0, Frequency.Spring(springConstant: 2 * fourPiSquared, mass: 2.0), 10);
        Assert.Equal(1.0, Frequency.Pendulum(length: 9.81 / fourPiSquared, gravity: 9.81), 10);

        // A metre long pendulum on the Earth swings in about 2 s
        Assert.Equal(2.006, Time.FromFrequency(Frequency.Pendulum(1.0, 9.81)), 3);
    }

    [Fact]
    public void KineticEnergyOfIntegersIsNotZero()
    {
        Assert.Equal(9, KineticEnergy.Linear(2, 3));
        Assert.Equal(25, KineticEnergy.Linear(2, (3, 4)));
        Assert.Equal(9, KineticEnergy.Spinning(2, 3));
    }

    [Fact]
    public void ReducedMassOfTheSunAndTheEarthFitsFloat()
        => Assert.Equal(1.0, ReducedMass.FromMasses(1.989e30f, 5.972e24f) / 5.972e24, 5);

    [Fact]
    public void FromGravitationInvertsTheForceOfEitherSign()
    {
        const double sun = 1.989e30, earth = 5.972e24, distance = 1.496e11, g = GravitationalConstant.Value;
        double force = SPhysics.Gravitation.GravitationalForce.FromMasses(sun, earth, distance);

        Assert.True(force < 0.0);
        Assert.Equal(1.0, Distance.FromGravitation(sun, earth, force, g) / distance, 12);
        Assert.Equal(1.0, Distance.FromGravitation(sun, earth, -force, g) / distance, 12);
        Assert.Equal(1.0, Mass.FromGravitation(force, distance, earth, g) / sun, 12);
        Assert.Equal(1.0, Distance.FromGravitation((float)sun, (float)earth, (float)force, (float)g) / distance, 5);
        Assert.Equal(1.0, Mass.FromGravitation((float)force, (float)distance, (float)earth, (float)g) / sun, 5);
    }

    // p^2 of the Earth is 3e58 and leaves float
    [Fact]
    public void KineticEnergyFromTheMomentumOfAPlanetFitsAFloat()
        => Assert.Equal(2.6866e33f, KineticEnergy.FromMomentum(momentum: 1.7916e29f, mass: 5.9738e24f), 1e29f);

    // d^3 is 3e42 and leaves float
    [Fact]
    public void TidalAccelerationFarAwayFitsAFloat()
    {
        double expected = Acceleration.Tidal(8.5e36, 5e9, 1.5e14, GravitationalConstant.Value);

        Assert.Equal(expected, Acceleration.Tidal(8.5e36f, 5e9f, 1.5e14f, (float)GravitationalConstant.Value), expected * 1e-6);
    }

    [Fact]
    public void DragForceOfIntegersIsNotZero()
        => Assert.Equal(27, DragForce.InFluid(fluidDensity: 2, flowVelocity: 3, area: 3, dragCoefficient: 1));
}
