using Xunit;
using static SPhysics.Tests.Simulation.NBodyGravityKernelTests;
using SPhysics.Gravitation;
using SPhysics.Simulation;

namespace SPhysics.Tests.Gravitation;

public class GravitationalPotentialTests
{
    [Fact]
    public void SoftenedWithoutSofteningEqualsThePointPotential()
    {
        double softened = GravitationalPotential.Softened(mass: 5.0, distanceSquared: 16.0, softening: 0.0, gravitationalConstant: 2.0);

        Assert.Equal(GravitationalPotential.FromMass(5.0, 4.0, 2.0), softened, 12);
    }

    [Fact]
    public void SoftenedAtTheSourcePointStaysFinite()
    {
        double softened = GravitationalPotential.Softened(mass: 3.0, distanceSquared: 0.0, softening: 0.5, gravitationalConstant: 1.0);

        // -G * m / softening
        Assert.Equal(-6.0, softened, 12);
    }

    [Fact]
    public void SoftenedIsThePotentialOfTheNBodyAccelerations()
    {
        // The pull NBodyGravity computes has to be minus the gradient of the softened potential.
        const double mass = 7.0;
        const double gravitationalConstant = 1.5;
        const double softening = 0.3;
        const double x = 1.2;
        const double step = 1e-6;

        var positions = new (double X, double Y)[] { (0.0, 0.0), (x, 0.0) };
        var masses = new[] { mass, 0.0 };
        var accelerations = new (double X, double Y)[2];
        NBodyGravity.ComputeAccelerations<double>(positions, masses, gravitationalConstant, softening, accelerations);

        double gradient = (Potential(x + step) - Potential(x - step)) / (2 * step);

        Assert.Equal(-gradient, accelerations[1].X, 8);

        static double Potential(double distance)
            => GravitationalPotential.Softened(mass, distance * distance, softening, gravitationalConstant);
    }

    [Fact]
    public void SoaSoftenedMatchesTheDirectSumUpToRounding()
    {
        var random = new Random(31);
        for (int run = 0; run < 400; run++)
        {
            int n = random.Next(0, 70);
            var (x, y, z) = (Values(random, n), Values(random, n), Values(random, n));
            var masses = Values(random, n).Select(Math.Abs).ToArray();
            var at = (X: 3.0, Y: -7.0, Z: 11.0);

            double planar = Enumerable.Range(0, n)
                .Sum(j => GravitationalPotential.Softened(masses[j], Square(x[j] - at.X) + Square(y[j] - at.Y), 0.3, 2.0));
            double spatial = Enumerable.Range(0, n)
                .Sum(j => GravitationalPotential.Softened(masses[j], Square(x[j] - at.X) + Square(y[j] - at.Y) + Square(z[j] - at.Z), 0.3, 2.0));

            Assert.InRange(GravitationalPotential.Soa.Softened<double>((at.X, at.Y), x, y, masses, 0.3, 2.0) - planar, planar * 1e-12, -planar * 1e-12);
            Assert.InRange(GravitationalPotential.Soa.Softened<double>(at, x, y, z, masses, 0.3, 2.0) - spatial, spatial * 1e-12, -spatial * 1e-12);
        }
    }

    [Fact]
    public void SoaSoftenedRunsForNumberTypesWithoutVectorsAndRejectsSpansOfDifferentLengths()
    {
        Half[] x = [(Half)2];
        Half[] y = [(Half)0];

        Assert.Equal((Half)(-4), GravitationalPotential.Soa.Softened<Half>(default, x, y, [(Half)8], Half.Zero, Half.One));
        Assert.Throws<ArgumentException>(() => GravitationalPotential.Soa.Softened<Half>(default, x, y, [], Half.Zero, Half.One));
    }

    private static double Square(double value) => value * value;
}
