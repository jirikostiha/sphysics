using SPhysics.Mechanics;
using Xunit;

namespace SPhysics.Tests.Mechanics;

/// <summary> Nodal and apsidal precession of orbits around the oblate Earth. </summary>
public class OrbitalPrecessionTests
{
    // the standard gravitational parameter as the mass, with the gravitational constant 1
    private const double Earth = 3.986004418e14;
    private const double EquatorialRadius = 6_378_137.0;
    private const double J2 = 1.08263e-3;

    [Fact]
    public void SunSynchronousOrbitTurnsItsPlaneOnceAYearEastward()
    {
        // 700 km high, inclined 98.19 degrees
        double rate = Precession.Nodal(Earth, EquatorialRadius, J2, EquatorialRadius + 700e3, 0.0, 98.19 * Math.PI / 180, 1.0);

        double oncePerYear = 2 * Math.PI / (365.2422 * 86_400);
        Assert.Equal(oncePerYear, rate, 0.01 * oncePerYear);
    }

    [Fact]
    public void PrecessionsOfAPolarOrbitAreNoneOfTheNodeAndBackwardOfThePericenter()
    {
        double nodal = Precession.Nodal(Earth, EquatorialRadius, J2, 7_000e3, 0.01, Math.PI / 2, 1.0);
        double apsidal = Precession.Apsidal(Earth, EquatorialRadius, J2, 7_000e3, 0.01, Math.PI / 2, 1.0);

        Assert.Equal(0.0, nodal, 1e-20);
        Assert.True(apsidal < 0.0);
    }

    [Fact]
    public void PericenterStandsStillAtTheCriticalInclination()
    {
        double critical = Math.Acos(Math.Sqrt(0.2));

        double apsidal = Precession.Apsidal(Earth, EquatorialRadius, J2, 26_600e3, 0.74, critical, 1.0);
        double equatorial = Precession.Apsidal(Earth, EquatorialRadius, J2, 26_600e3, 0.74, 0.0, 1.0);

        Assert.Equal(0.0, apsidal, 1e-12 * equatorial);
        Assert.True(equatorial > 0.0);
    }
}
