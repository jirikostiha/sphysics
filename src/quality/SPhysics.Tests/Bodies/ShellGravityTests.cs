using SMath.Geometry3D;
using SPhysics.Gravitation;
using Xunit;

namespace SPhysics.Tests.Bodies;

/// <summary> Gravitational field and self energy of a uniform spherical SphericalShell.Region. </summary>
public class ShellGravityTests
{
    private const int Precision = 12;
    private const double Mass = 5.0, Inner = 1.0, Outer = 3.0, G = 2.0;

    [Fact]
    public void FieldOutsideIsThatOfAPointMass()
    {
        Assert.Equal(GravitationalIntensity.FromMass(Mass, 4.0, G), SphericalShell.Region.GravitationalIntensity.FromMass(Mass, Inner, Outer, 4.0, G), Precision);
        Assert.Equal(GravitationalPotential.FromMass(Mass, 4.0, G), SphericalShell.Region.GravitationalPotential.FromMass(Mass, Inner, Outer, 4.0, G), Precision);
    }

    [Theory]
    [InlineData(0.0)]
    [InlineData(0.5)]
    [InlineData(1.0)]
    public void CavityFeelsNoFieldAndAConstantPotential(double distance)
    {
        Assert.Equal(0.0, SphericalShell.Region.GravitationalIntensity.FromMass(Mass, Inner, Outer, distance, G));
        Assert.Equal(
            SphericalShell.Region.GravitationalPotential.FromMass(Mass, Inner, Outer, 0.0, G),
            SphericalShell.Region.GravitationalPotential.FromMass(Mass, Inner, Outer, distance, G),
            Precision);
    }

    [Theory]
    [InlineData(Inner)]
    [InlineData(Outer)]
    public void FieldIsContinuousAtBothSurfaces(double surface)
    {
        const double step = 1e-9;
        Assert.Equal(
            SphericalShell.Region.GravitationalIntensity.FromMass(Mass, Inner, Outer, surface + step, G),
            SphericalShell.Region.GravitationalIntensity.FromMass(Mass, Inner, Outer, surface - step, G),
            7);
        Assert.Equal(
            SphericalShell.Region.GravitationalPotential.FromMass(Mass, Inner, Outer, surface + step, G),
            SphericalShell.Region.GravitationalPotential.FromMass(Mass, Inner, Outer, surface - step, G),
            7);
    }

    [Fact]
    public void IntensityInTheMaterialIsTheSlopeOfThePotential()
    {
        // g = -dphi/dr, checked by a central difference in the middle of the material
        const double step = 1e-6, distance = 2.0;
        double above = SphericalShell.Region.GravitationalPotential.FromMass(Mass, Inner, Outer, distance + step, G);
        double below = SphericalShell.Region.GravitationalPotential.FromMass(Mass, Inner, Outer, distance - step, G);

        Assert.Equal(-(above - below) / (2 * step), SphericalShell.Region.GravitationalIntensity.FromMass(Mass, Inner, Outer, distance, G), 6);
    }

    [Theory]
    [InlineData(0.5)]
    [InlineData(2.0)]
    [InlineData(4.0)]
    public void ShellWithoutACavityIsABall(double distance)
    {
        Assert.Equal(Sphere.Region.GravitationalIntensity.FromMass(Mass, Outer, distance, G), SphericalShell.Region.GravitationalIntensity.FromMass(Mass, 0.0, Outer, distance, G), Precision);
        Assert.Equal(Sphere.Region.GravitationalPotential.FromMass(Mass, Outer, distance, G), SphericalShell.Region.GravitationalPotential.FromMass(Mass, 0.0, Outer, distance, G), Precision);
        Assert.Equal(Sphere.Region.GravitationalEnergy.FromMass(Mass, Outer, G), SphericalShell.Region.GravitationalEnergy.FromMass(Mass, 0.0, Outer, G), Precision);
    }

    [Fact]
    public void InfinitelyThinShellIsAHollowSphere()
    {
        // -G m / r inside and -G m^2 / (2 r) of self energy, the charge on a conducting sphere
        Assert.Equal(-G * Mass / Outer, SphericalShell.Region.GravitationalPotential.FromMass(Mass, Outer, Outer, 1.0, G), Precision);
        Assert.Equal(-G * Mass * Mass / (2 * Outer), SphericalShell.Region.GravitationalEnergy.FromMass(Mass, Outer, Outer, G), Precision);
    }

    [Fact]
    public void SelfEnergyIsTheWorkOfAssemblingTheShellLayerByLayer()
    {
        // U = -integral of G * m(r) * dm / r from the cavity out, by the midpoint rule
        const int steps = 200_000;
        double density = Mass / (4.0 / 3.0 * Math.PI * (Outer * Outer * Outer - Inner * Inner * Inner));
        double width = (Outer - Inner) / steps, energy = 0.0;
        for (int i = 0; i < steps; i++)
        {
            double r = Inner + (i + 0.5) * width;
            double enclosed = 4.0 / 3.0 * Math.PI * density * (r * r * r - Inner * Inner * Inner);
            energy -= G * enclosed * 4.0 * Math.PI * density * r * r * width / r;
        }

        Assert.Equal(energy, SphericalShell.Region.GravitationalEnergy.FromMass(Mass, Inner, Outer, G), 8);
    }

    [Fact]
    public void ShellOfTheSizeOfTheEarthFitsFloat()
    {
        const float mass = 4e24f, inner = 3.48e6f, outer = 6.37e6f, distance = 5e6f, g = 6.6743e-11f;
        Assert.Equal(1.0, SphericalShell.Region.MomentOfInertia.FromMass(mass, inner, outer) / SphericalShell.Region.MomentOfInertia.FromMass((double)mass, inner, outer), 5);
        Assert.Equal(1.0, SphericalShell.Region.GravitationalEnergy.FromMass(mass, inner, outer, g) / SphericalShell.Region.GravitationalEnergy.FromMass((double)mass, inner, outer, g), 5);
        Assert.Equal(1.0, SphericalShell.Region.GravitationalIntensity.FromMass(mass, inner, outer, distance, g) / SphericalShell.Region.GravitationalIntensity.FromMass((double)mass, inner, outer, distance, g), 5);
        Assert.Equal(1.0, SphericalShell.Region.GravitationalPotential.FromMass(mass, inner, outer, distance, g) / SphericalShell.Region.GravitationalPotential.FromMass((double)mass, inner, outer, distance, g), 5);
    }
}
