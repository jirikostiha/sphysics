using SMath.Geometry2D;
using SMath.Geometry3D;
using Xunit;

namespace SPhysics.Tests.Bodies;

/// <summary> Gravitational field of a uniform box and of a thin rectangular plate in its plane. </summary>
public class BoxGravityTests
{
    private const double Mass = 5.0;
    private const double G = 1.5;
    private const double A = 2.0;
    private const double B = 3.0;
    private const double C = 4.0;

    [Fact]
    public void BoxIntensityNearItIsTheSumOverItsVolume()
    {
        var point = (X: 2.5, Y: 0.3, Z: -0.7);

        var intensity = Cuboid.Region.GravitationalIntensity.FromMass(Mass, A, B, C, point, G);

        var summed = SummedOverBox(point);
        Assert.Equal(summed.X, intensity.X, 1e-4 * Math.Abs(summed.X));
        Assert.Equal(summed.Y, intensity.Y, 1e-3 * Math.Abs(summed.X));
        Assert.Equal(summed.Z, intensity.Z, 1e-3 * Math.Abs(summed.X));
    }

    [Fact]
    public void BoxFarAwayPullsAsAPointOfItsMass()
    {
        var point = (X: 100.0, Y: 37.0, Z: -20.0);

        var intensity = Cuboid.Region.GravitationalIntensity.FromMass(Mass, A, B, C, point, G);
        double potential = Cuboid.Region.GravitationalPotential.FromMass(Mass, A, B, C, point, G);

        double r = Math.Sqrt(point.X * point.X + point.Y * point.Y + point.Z * point.Z);
        double pull = G * Mass / (r * r * r);
        Assert.Equal(-pull * point.X, intensity.X, 1e-3 * pull * r);
        Assert.Equal(-pull * point.Y, intensity.Y, 1e-3 * pull * r);
        Assert.Equal(-pull * point.Z, intensity.Z, 1e-3 * pull * r);
        Assert.Equal(-G * Mass / r, potential, 1e-3 * G * Mass / r);
    }

    [Fact]
    public void BoxIntensityIsTheSlopeOfItsPotential()
    {
        var point = (X: 1.7, Y: -0.4, Z: 2.6);
        const double h = 1e-5;

        var intensity = Cuboid.Region.GravitationalIntensity.FromMass(Mass, A, B, C, point, G);

        double Potential(double dx, double dy, double dz)
            => Cuboid.Region.GravitationalPotential.FromMass(Mass, A, B, C, (point.X + dx, point.Y + dy, point.Z + dz), G);
        Assert.Equal(-(Potential(h, 0, 0) - Potential(-h, 0, 0)) / (2 * h), intensity.X, 1e-7);
        Assert.Equal(-(Potential(0, h, 0) - Potential(0, -h, 0)) / (2 * h), intensity.Y, 1e-7);
        Assert.Equal(-(Potential(0, 0, h) - Potential(0, 0, -h)) / (2 * h), intensity.Z, 1e-7);
    }

    [Fact]
    public void BoxPullsNothingAtItsCentreAndStaysFiniteOnItsCorner()
    {
        var centre = Cuboid.Region.GravitationalIntensity.FromMass(Mass, A, B, C, (0.0, 0.0, 0.0), G);
        var corner = Cuboid.Region.GravitationalIntensity.FromMass(Mass, A, B, C, (A / 2, B / 2, C / 2), G);
        double cornerPotential = Cuboid.Region.GravitationalPotential.FromMass(Mass, A, B, C, (A / 2, B / 2, C / 2), G);

        Assert.Equal((0.0, 0.0, 0.0), centre);
        Assert.True(double.IsFinite(corner.X) && double.IsFinite(corner.Y) && double.IsFinite(corner.Z));
        Assert.True(double.IsFinite(cornerPotential));
    }

    [Theory]
    [InlineData(2.3, 0.4)]
    // on the line of the edge at x = A / 2, the whole edge behind the point
    [InlineData(1.0, 2.5)]
    public void PlateIntensityNearItIsTheSumOverItsArea(double x, double y)
    {
        var intensity = Rectangle.Region.GravitationalIntensity.FromMass(Mass, A, B, (x, y), G);

        var summed = SummedOverPlate((x, y));
        double size = Math.Sqrt(summed.X * summed.X + summed.Y * summed.Y);
        Assert.Equal(summed.X, intensity.X, 1e-3 * size);
        Assert.Equal(summed.Y, intensity.Y, 1e-3 * size);
    }

    [Fact]
    public void PlateFarAwayPullsAsAPointOfItsMass()
    {
        var point = (X: -80.0, Y: 45.0);

        var intensity = Rectangle.Region.GravitationalIntensity.FromMass(Mass, A, B, point, G);
        double potential = Rectangle.Region.GravitationalPotential.FromMass(Mass, A, B, point, G);

        double r = Math.Sqrt(point.X * point.X + point.Y * point.Y);
        double pull = G * Mass / (r * r * r);
        Assert.Equal(-pull * point.X, intensity.X, 1e-3 * pull * r);
        Assert.Equal(-pull * point.Y, intensity.Y, 1e-3 * pull * r);
        Assert.Equal(-G * Mass / r, potential, 1e-3 * G * Mass / r);
    }

    [Fact]
    public void PlateIntensityIsTheSlopeOfItsPotential()
    {
        var point = (X: -1.6, Y: 2.1);
        const double h = 1e-5;

        var intensity = Rectangle.Region.GravitationalIntensity.FromMass(Mass, A, B, point, G);

        double Potential(double dx, double dy) => Rectangle.Region.GravitationalPotential.FromMass(Mass, A, B, (point.X + dx, point.Y + dy), G);
        Assert.Equal(-(Potential(h, 0) - Potential(-h, 0)) / (2 * h), intensity.X, 1e-7);
        Assert.Equal(-(Potential(0, h) - Potential(0, -h)) / (2 * h), intensity.Y, 1e-7);
    }

    [Fact]
    public void BoxFieldGoesOnSmoothlyWhereTheExpansionTakesOver()
    {
        // fifty diagonals away, along a direction off the axes
        double far = 50 * Math.Sqrt(A * A + B * B + C * C);
        var (dx, dy, dz) = (0.6, -0.48, 0.64);
        var near = (X: dx * far * (1 - 1e-9), Y: dy * far * (1 - 1e-9), Z: dz * far * (1 - 1e-9));
        var beyond = (X: dx * far * (1 + 1e-9), Y: dy * far * (1 + 1e-9), Z: dz * far * (1 + 1e-9));

        var inside = Cuboid.Region.GravitationalIntensity.FromMass(Mass, A, B, C, near, G);
        var outside = Cuboid.Region.GravitationalIntensity.FromMass(Mass, A, B, C, beyond, G);
        double insidePotential = Cuboid.Region.GravitationalPotential.FromMass(Mass, A, B, C, near, G);
        double outsidePotential = Cuboid.Region.GravitationalPotential.FromMass(Mass, A, B, C, beyond, G);

        double size = G * Mass / (far * far);
        Assert.Equal(inside.X, outside.X, 1e-8 * size);
        Assert.Equal(inside.Y, outside.Y, 1e-8 * size);
        Assert.Equal(inside.Z, outside.Z, 1e-8 * size);
        Assert.Equal(insidePotential, outsidePotential, 1e-8 * size * far);
    }

    [Fact]
    public void PlateFieldGoesOnSmoothlyWhereTheExpansionTakesOver()
    {
        double far = 50 * Math.Sqrt(A * A + B * B);
        var (dx, dy) = (-0.8, 0.6);
        var near = (X: dx * far * (1 - 1e-9), Y: dy * far * (1 - 1e-9));
        var beyond = (X: dx * far * (1 + 1e-9), Y: dy * far * (1 + 1e-9));

        var inside = Rectangle.Region.GravitationalIntensity.FromMass(Mass, A, B, near, G);
        var outside = Rectangle.Region.GravitationalIntensity.FromMass(Mass, A, B, beyond, G);

        double size = G * Mass / (far * far);
        Assert.Equal(inside.X, outside.X, 1e-8 * size);
        Assert.Equal(inside.Y, outside.Y, 1e-8 * size);
        Assert.Equal(
            Rectangle.Region.GravitationalPotential.FromMass(Mass, A, B, near, G),
            Rectangle.Region.GravitationalPotential.FromMass(Mass, A, B, beyond, G),
            1e-8 * size * far);
    }

    [Fact]
    public void BoxAMillionTimesItsSizeAwayPullsAsAPointOfItsMass()
    {
        var point = (X: 3e6, Y: -4e6, Z: 1.2e7);

        var intensity = Cuboid.Region.GravitationalIntensity.FromMass(Mass, A, B, C, point, G);

        double r = 1.3e7;
        double pull = G * Mass / (r * r * r);
        Assert.Equal(-pull * point.X, intensity.X, 1e-9 * pull * r);
        Assert.Equal(-pull * point.Y, intensity.Y, 1e-9 * pull * r);
        Assert.Equal(-pull * point.Z, intensity.Z, 1e-9 * pull * r);
    }

    [Theory]
    [InlineData(5.0)]
    [InlineData(20.0)]
    [InlineData(49.0)]
    [InlineData(1e3)]
    [InlineData(1e8)]
    public void SinglePrecisionFieldAwayFromTheBodyKeepsItsDigits(double diagonals)
    {
        // a body the size of an asteroid
        const double mass = 1e15, a = 1e4, b = 1.5e4, c = 2e4;
        double r = diagonals * Math.Sqrt(a * a + b * b + c * c);
        var point = (X: 0.6 * r, Y: -0.48 * r, Z: 0.64 * r);
        var single = (X: (float)point.X, Y: (float)point.Y, Z: (float)point.Z);

        var box = Cuboid.Region.GravitationalIntensity.FromMass(mass, a, b, c, point, G);
        var boxSingle = Cuboid.Region.GravitationalIntensity.FromMass((float)mass, (float)a, (float)b, (float)c, single, (float)G);
        var plate = Rectangle.Region.GravitationalIntensity.FromMass(mass, a, b, (point.X, point.Y), G);
        var plateSingle = Rectangle.Region.GravitationalIntensity.FromMass((float)mass, (float)a, (float)b, (single.X, single.Y), (float)G);

        Assert.Equal(1.0, boxSingle.X / box.X, 1e-4);
        Assert.Equal(1.0, boxSingle.Y / box.Y, 1e-4);
        Assert.Equal(1.0, boxSingle.Z / box.Z, 1e-4);
        Assert.Equal(1.0, plateSingle.X / plate.X, 1e-4);
        Assert.Equal(1.0, plateSingle.Y / plate.Y, 1e-4);
        Assert.Equal(
            1.0,
            Cuboid.Region.GravitationalPotential.FromMass((float)mass, (float)a, (float)b, (float)c, single, (float)G)
                / Cuboid.Region.GravitationalPotential.FromMass(mass, a, b, c, point, G),
            1e-4);
        Assert.Equal(
            1.0,
            Rectangle.Region.GravitationalPotential.FromMass((float)mass, (float)a, (float)b, (single.X, single.Y), (float)G)
                / Rectangle.Region.GravitationalPotential.FromMass(mass, a, b, (point.X, point.Y), G),
            1e-4);
    }

    [Fact]
    public void PlatePullsNothingAtItsCentre()
    {
        Assert.Equal((0.0, 0.0), Rectangle.Region.GravitationalIntensity.FromMass(Mass, A, B, (0.0, 0.0), G));
    }

    // the pull of the box summed over the cells of a fine grid, each a point of its mass at its centre
    private static (double X, double Y, double Z) SummedOverBox((double X, double Y, double Z) point, int n = 80)
    {
        double cell = Mass / (n * n * n);
        var (x, y, z) = (0.0, 0.0, 0.0);
        for (int i = 0; i < n; i++)
        {
            double u = (i + 0.5) / n * A - A / 2 - point.X;
            for (int j = 0; j < n; j++)
            {
                double v = (j + 0.5) / n * B - B / 2 - point.Y;
                for (int k = 0; k < n; k++)
                {
                    double w = (k + 0.5) / n * C - C / 2 - point.Z;
                    double r2 = u * u + v * v + w * w;
                    double pull = G * cell / (r2 * Math.Sqrt(r2));
                    x += pull * u;
                    y += pull * v;
                    z += pull * w;
                }
            }
        }

        return (x, y, z);
    }

    private static (double X, double Y) SummedOverPlate((double X, double Y) point, int n = 2000)
    {
        double cell = Mass / (n * n);
        var (x, y) = (0.0, 0.0);
        for (int i = 0; i < n; i++)
        {
            double u = (i + 0.5) / n * A - A / 2 - point.X;
            for (int j = 0; j < n; j++)
            {
                double v = (j + 0.5) / n * B - B / 2 - point.Y;
                double r2 = u * u + v * v;
                double pull = G * cell / (r2 * Math.Sqrt(r2));
                x += pull * u;
                y += pull * v;
            }
        }

        return (x, y);
    }
}
