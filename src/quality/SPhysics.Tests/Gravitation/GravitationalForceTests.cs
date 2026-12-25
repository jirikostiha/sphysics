using SPhysics.Gravitation;
using SPhysics.Simulation;
using Xunit;

namespace SPhysics.Tests.Gravitation;

public class GravitationalForceTests
{
    [Fact]
    public void EvalAvoidsZeroDistance()
    {
        // two points at the same place exert no force on each other
        (double X, double Y)[] positions = [(0.0, 0.0), (0.0, 0.0)];
        double[] masses = [1.0, 1.0];

        var (Fx, Fy) = GravitationalForce.FromBodies<double>(positions, masses, 0, 1.0);

        Assert.Equal(0.0, Fx);
        Assert.Equal(0.0, Fy);
    }

    [Fact]
    public void EvalUsesInverseSquareLaw()
    {
        // Two unit masses 2 units apart on the x axis, G = 1 => |F| = G*m1*m2/r^2 = 0.25
        (double X, double Y)[] positions = [(0.0, 0.0), (2.0, 0.0)];
        double[] masses = [1.0, 1.0];

        var (Fx, Fy) = GravitationalForce.FromBodies<double>(positions, masses, 0, 1.0);

        Assert.Equal(0.25, Fx, 10);
        Assert.Equal(0.0, Fy, 10);
    }

    [Fact]
    public void EvalFromTargetPointUsesInverseSquareLaw()
    {
        (double X, double Y)[] positions = [(0.0, 2.0)];
        double[] masses = [1.0];

        var (Fx, Fy) = GravitationalForce.FromBodies<double>((0.0, 0.0), 1.0, positions, masses, 1.0);

        Assert.Equal(0.0, Fx, 10);
        Assert.Equal(0.25, Fy, 10);
    }

    [Fact]
    public void EvalObeysNewtonsThirdLaw()
    {
        (double X, double Y)[] positions = [(0.0, 0.0), (2.0, 0.0)];
        double[] masses = [3.0, 4.0];

        var (f0x, f0y) = GravitationalForce.FromBodies<double>(positions, masses, 0, 1.0);
        var (f1x, f1y) = GravitationalForce.FromBodies<double>(positions, masses, 1, 1.0);

        Assert.Equal(-f0x, f1x, 10);
        Assert.Equal(-f0y, f1y, 10);
    }

    [Fact]
    public void EvalRejectsAMassMissing()
    {
        Assert.Throws<ArgumentException>(() => GravitationalForce.FromBodies<double>([(0.0, 0.0), (1.0, 0.0)], [1.0], 0, 1.0));
    }

    [Fact]
    public void EvalAgreesWithNBodyGravityAccelerations()
    {
        // F_i = m_i * a_i, checked against the independent NBodyGravity implementation
        const double gravitationalConstant = 1.0;
        (double X, double Y)[] positions = [(0.0, 0.0), (3.0, 0.0), (0.0, 4.0)];
        double[] masses = [5.0, 2.0, 7.0];
        var accelerations = new (double X, double Y)[3];

        NBodyGravity.ComputeAccelerations<double>(positions, masses, gravitationalConstant, 0.0, accelerations);

        for (int i = 0; i < positions.Length; i++)
        {
            var (fx, fy) = GravitationalForce.FromBodies<double>(positions, masses, i, gravitationalConstant);

            Assert.Equal(masses[i] * accelerations[i].X, fx, 10);
            Assert.Equal(masses[i] * accelerations[i].Y, fy, 10);
        }
    }

    [Fact]
    public void FromMassesUsesTheGravitationalConstant()
    {
        Assert.Equal(GravitationalForce.FromMasses(2.0, 3.0, 4.0, GravitationalConstant.Value), GravitationalForce.FromMasses(2.0, 3.0, 4.0));
    }

    [Fact]
    public void ForceAndEnergyOfTheSunAndTheEarthFitFloat()
    {
        const float sun = 1.989e30f, earth = 5.972e24f, distance = 1.496e11f;
        double force = GravitationalForce.FromMasses((double)sun, earth, distance);

        Assert.Equal(1.0, GravitationalForce.FromMasses(sun, earth, distance) / force, 5);
        Assert.Equal(1.0, GravitationalEnergy.FromMasses(sun, earth, distance) / GravitationalEnergy.FromMasses((double)sun, earth, distance), 5);

        var (fx, fy) = GravitationalForce.FromBodies<float>([(0f, 0f), (distance, 0f)], [earth, sun], 0, (float)GravitationalConstant.Value);
        Assert.Equal(1.0, fx / -force, 5);
        Assert.Equal(0f, fy);
    }
}
