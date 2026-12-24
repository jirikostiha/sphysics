using SPhysics.Fluids;
using SPhysics.Mechanics;
using Xunit;

namespace SPhysics.Tests.Fluids;

public class FluidTests
{
    private const double WaterDensity = 1_000.0;
    private const double AirDensity = 1.225;
    private const double G = 9.81;

    [Fact]
    public void BuoyantForceEqualsWeightOfDisplacedFluid()
    {
        // A litre of water displaced weighs 9.81 N
        Assert.Equal(9.81, BuoyantForce.FromDisplacedVolume(fluidDensity: WaterDensity, gravity: G, displacedVolume: 0.001), 10);
    }

    [Fact]
    public void HydrostaticPressureAtTenMetresOfWaterIsAboutOneAtmosphere()
    {
        Assert.Equal(98_100.0, Pressure.Hydrostatic(fluidDensity: WaterDensity, gravity: G, depth: 10.0), 10);
    }

    [Fact]
    public void DynamicPressureOfAirAtTenMetresPerSecond()
    {
        Assert.Equal(61.25, Pressure.Dynamic(AirDensity, 10.0), 10);
    }

    [Fact]
    public void DragIsTheDynamicPressureTimesAreaAndCoefficient()
    {
        Assert.Equal(Pressure.Dynamic(AirDensity, 30.0) * 0.5 * 0.47, DragForce.InFluid(AirDensity, 30.0, 0.5, 0.47), 10);
    }

    [Fact]
    public void TorricelliSpeedIsTheSpeedOfAFreeFallFromTheSurface()
    {
        Assert.Equal(Velocity.FromDistance(0.0, G, 5.0), Velocity.Torricelli(G, 5.0), 12);
    }

    [Fact]
    public void OutflowTurnsHydrostaticIntoDynamicPressure()
    {
        // Bernoulli: the outflow at depth h carries as dynamic pressure what the column holds as hydrostatic
        const double depth = 3.0;

        Assert.Equal(Pressure.Hydrostatic(WaterDensity, G, depth), Pressure.Dynamic(WaterDensity, Velocity.Torricelli(G, depth)), 9);
    }

    [Fact]
    public void HydrostaticPressureTimesAreaIsBuoyancyOfSubmergedColumn()
    {
        // The pressure difference over the height of a submerged column, times its base, is its buoyancy
        const double area = 0.3, top = 2.0, height = 0.5;
        var lift = (Pressure.Hydrostatic(WaterDensity, G, top + height) - Pressure.Hydrostatic(WaterDensity, G, top)) * area;

        Assert.Equal(BuoyantForce.FromDisplacedVolume(WaterDensity, G, area * height), lift, 8);
    }

    [Fact]
    public void DragAtTerminalVelocityBalancesWeight()
    {
        const double mass = 80.0, area = 0.7, dragCoefficient = 1.0;
        var terminal = Velocity.Terminal(mass, G, AirDensity, area, dragCoefficient);

        Assert.Equal(mass * G, DragForce.InFluid(AirDensity, terminal, area, dragCoefficient), 8);
    }

    [Fact]
    public void StokesDragAtTerminalVelocityBalancesWeight()
    {
        // A small ball sinking in glycerine: drag balances the weight less the buoyancy at v = 2/9 * (rho_b - rho_f) * g * r^2 / eta
        const double viscosity = 1.41, radius = 1e-3, ballDensity = 7_870.0, fluidDensity = 1_260.0;
        var volume = 4.0 / 3.0 * Math.PI * radius * radius * radius;
        var terminal = 2.0 / 9.0 * (ballDensity - fluidDensity) * G * radius * radius / viscosity;

        Assert.Equal((ballDensity - fluidDensity) * volume * G, DragForce.Stokes(viscosity, radius, terminal), 12);
        Assert.True(ReynoldsNumber.FromDynamicViscosity(fluidDensity, terminal, 2 * radius, viscosity) < 1.0);
    }

    [Fact]
    public void StokesDragIsLinearInVelocity()
    {
        Assert.Equal(2 * DragForce.Stokes(1e-3, 0.01, 0.5), DragForce.Stokes(1e-3, 0.01, 1.0), 15);
        Assert.Equal(6 * Math.PI, DragForce.Stokes(1.0, 1.0, 1.0), 12);
    }

    [Fact]
    public void DragCoefficientsOfBluffBodies()
    {
        Assert.Equal(1.05, SMath.Geometry3D.Cube.Region.DragCoefficient.FaceOn);
        Assert.Equal(0.80, SMath.Geometry3D.Cube.Region.DragCoefficient.EdgeOn);
        Assert.Equal(1.15, SMath.Geometry3D.Cylinder.Region.DragCoefficient.ShortAlongTheFlow);
        Assert.Equal(0.82, SMath.Geometry3D.Cylinder.Region.DragCoefficient.LongAlongTheFlow);
        Assert.Equal(1.2, SMath.Geometry3D.Cylinder.Region.DragCoefficient.AcrossTheFlow);
    }

    [Fact]
    public void CubeTurnedToTheFlowByAnEdgeFallsSlowerThanFaceOn()
    {
        // a 10 cm steel cube in air; turned by 45 degrees it shows sqrt(2) times the area but has less drag per area
        const double edge = 0.1, mass = 7.87;
        double faceOn = Velocity.Terminal(mass, G, AirDensity, edge * edge, SMath.Geometry3D.Cube.Region.DragCoefficient.FaceOn);
        double edgeOn = Velocity.Terminal(mass, G, AirDensity, Math.Sqrt(2) * edge * edge, SMath.Geometry3D.Cube.Region.DragCoefficient.EdgeOn);

        Assert.True(faceOn > edgeOn);
        Assert.Equal(mass * G, DragForce.InFluid(AirDensity, faceOn, edge * edge, 1.05), 8);
    }

    [Fact]
    public void ReynoldsNumberOfWaterInPipe()
    {
        // Water at 20 °C, 1 m/s in a pipe of 0.1 m diameter
        Assert.Equal(99_800.0, ReynoldsNumber.FromDynamicViscosity(fluidDensity: 998.0, flowVelocity: 1.0, characteristicLength: 0.1, dynamicViscosity: 1.0e-3), 6);
    }

    [Fact]
    public void FormulasAreGenericOverFloat()
    {
        Assert.Equal(98_100f, Pressure.Hydrostatic(1_000f, 9.81f, 10f), 1);
        Assert.Equal(9.81f, BuoyantForce.FromDisplacedVolume(1_000f, 9.81f, 0.001f), 4);
    }
}
