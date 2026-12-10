using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class OrbitPropagationTests
{
    private const double Mass = 3.0;
    private const double GravitationalConstant = 2.0;
    private const double Mu = Mass * GravitationalConstant;

    internal static void AssertClose((double X, double Y, double Z) expected, (double X, double Y, double Z) actual, double tolerance)
    {
        double scale = Math.Max(1.0, Math.Sqrt(expected.X * expected.X + expected.Y * expected.Y + expected.Z * expected.Z));
        Assert.InRange(Math.Abs(expected.X - actual.X) / scale, 0.0, tolerance);
        Assert.InRange(Math.Abs(expected.Y - actual.Y) / scale, 0.0, tolerance);
        Assert.InRange(Math.Abs(expected.Z - actual.Z) / scale, 0.0, tolerance);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.3)]
    [InlineData(0.95)]
    public void PropagationAlongAnEllipseMatchesKeplersEquation(double eccentricity)
    {
        const double semiMajorAxis = 5.0;
        double p = SemiLatusRectum.FromSemiMajorAxis(semiMajorAxis, eccentricity);
        double meanMotion = Math.Sqrt(Mu / (semiMajorAxis * semiMajorAxis * semiMajorAxis));
        var start = OrbitalStateVectors.FromOrbitalElements(p, eccentricity, 0.4, 1.1, -0.7, 0.5, Mass, GravitationalConstant);
        double startMean = MeanAnomaly.FromEccentricAnomaly(EccentricAnomaly.FromTrueAnomaly(0.5, eccentricity), eccentricity);

        foreach (double time in new[] { 0.0, 0.3, 4.0, -9.0, 250.0 })
        {
            double trueAnomaly = TrueAnomaly.FromMeanAnomaly(startMean + meanMotion * time, eccentricity);
            var expected = OrbitalStateVectors.FromOrbitalElements(p, eccentricity, 0.4, 1.1, -0.7, trueAnomaly, Mass, GravitationalConstant);

            var actual = OrbitalStateVectors.FromStateVectors(start.Position, start.Velocity, time, Mass, GravitationalConstant);

            AssertClose(expected.Position, actual.Position, 1e-9);
            AssertClose(expected.Velocity, actual.Velocity, 1e-9);
        }
    }

    [Theory]
    [InlineData(1.5)]
    [InlineData(4.0)]
    public void PropagationAlongAHyperbolaMatchesKeplersEquation(double eccentricity)
    {
        const double semiMajorAxis = -2.0;
        double p = SemiLatusRectum.FromSemiMajorAxis(semiMajorAxis, eccentricity);
        double meanMotion = MeanMotion.FromSemiMajorAxis(Mass, 0.0, semiMajorAxis, GravitationalConstant);
        var start = OrbitalStateVectors.FromOrbitalElements(p, eccentricity, 2.0, -0.3, 0.9, -1.0, Mass, GravitationalConstant);
        double startMean = MeanAnomaly.FromHyperbolicAnomaly(HyperbolicAnomaly.FromTrueAnomaly(-1.0, eccentricity), eccentricity);

        foreach (double time in new[] { 0.5, 3.0, -1.0, 1e3 })
        {
            double hyperbolicAnomaly = HyperbolicAnomaly.FromMeanAnomaly(startMean + meanMotion * time, eccentricity);
            double trueAnomaly = TrueAnomaly.FromHyperbolicAnomaly(hyperbolicAnomaly, eccentricity);
            var expected = OrbitalStateVectors.FromOrbitalElements(p, eccentricity, 2.0, -0.3, 0.9, trueAnomaly, Mass, GravitationalConstant);

            var actual = OrbitalStateVectors.FromStateVectors(start.Position, start.Velocity, time, Mass, GravitationalConstant);

            AssertClose(expected.Position, actual.Position, 1e-9);
            AssertClose(expected.Velocity, actual.Velocity, 1e-9);
        }
    }

    [Fact]
    public void PropagationAlongAParabolaMatchesBarkersEquation()
    {
        const double p = 4.0;

        // a state exactly on a parabola: at the pericenter r = p / 2 with the escape speed
        (double X, double Y, double Z) position = (2.0, 0.0, 0.0);
        (double X, double Y, double Z) velocity = (0.0, Math.Sqrt(2.0 * Mu / 2.0), 0.0);

        foreach (double time in new[] { 0.5, 4.0, -3.0, 100.0 })
        {
            double trueAnomaly = TrueAnomaly.FromParabolicAnomaly(ParabolicAnomaly.FromTime(Mass, p, time, GravitationalConstant));
            var expected = OrbitalStateVectors.FromOrbitalElements(p, 1.0, 0.0, 0.0, 0.0, trueAnomaly, Mass, GravitationalConstant);

            var actual = OrbitalStateVectors.FromStateVectors(position, velocity, time, Mass, GravitationalConstant);

            AssertClose(expected.Position, actual.Position, 1e-9);
            AssertClose(expected.Velocity, actual.Velocity, 1e-9);
        }
    }

    [Fact]
    public void PropagationThereAndBackReturnsTheState()
    {
        var start = OrbitalStateVectors.FromOrbitalElements(3.0, 0.7, 0.2, 0.0, 1.0, 2.0, Mass, GravitationalConstant);
        var there = OrbitalStateVectors.FromStateVectors(start.Position, start.Velocity, 37.0, Mass, GravitationalConstant);
        var back = OrbitalStateVectors.FromStateVectors(there.Position, there.Velocity, -37.0, Mass, GravitationalConstant);

        AssertClose(start.Position, back.Position, 1e-10);
        AssertClose(start.Velocity, back.Velocity, 1e-10);
    }

    [Fact]
    public void PropagationInAPlaneKeepsThePlane()
    {
        var (position, velocity) = OrbitalStateVectors.FromStateVectors((1.0, 0.0), (0.0, Math.Sqrt(Mu)), Math.PI / Math.Sqrt(Mu), Mass, GravitationalConstant);

        // a half turn of the circular orbit of radius 1
        Assert.Equal(-1.0, position.X, 10);
        Assert.Equal(0.0, position.Y, 10);
        Assert.Equal(0.0, velocity.X, 10);
        Assert.Equal(-Math.Sqrt(Mu), velocity.Y, 10);
    }
}
