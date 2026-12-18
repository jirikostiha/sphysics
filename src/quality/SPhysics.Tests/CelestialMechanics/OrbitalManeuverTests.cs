using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

/// <summary> Delta-v and time of the transfers between circular orbits and of the plane changes. </summary>
public class OrbitalManeuverTests
{
    // the Earth, with the gravitational constant 1 and its standard gravitational parameter as the mass
    private const double Earth = 3.986004418e14;
    private const double LowOrbit = 6_678e3;
    private const double Geostationary = 42_164e3;

    [Fact]
    public void HohmannFromALowOrbitToTheGeostationaryTakesItsTextbookBurnsAndTime()
    {
        var (first, second) = DeltaV.Hohmann(Earth, LowOrbit, Geostationary, 1.0);
        double time = TimeOfFlight.Hohmann(Earth, LowOrbit, Geostationary, 1.0);

        Assert.Equal(Math.Sqrt(Earth / LowOrbit) * (Math.Sqrt(2 * Geostationary / (LowOrbit + Geostationary)) - 1), first, 1e-6);
        Assert.Equal(Math.Sqrt(Earth / Geostationary) * (1 - Math.Sqrt(2 * LowOrbit / (LowOrbit + Geostationary))), second, 1e-6);
        // about 3.89 km/s in 5.27 hours
        Assert.Equal(3_893.0, first + second, 5.0);
        Assert.Equal(5.27, time / 3_600, 0.01);
    }

    [Fact]
    public void HohmannDownwardBrakesByTheBurnsOfTheUpwardOne()
    {
        var (up1, up2) = DeltaV.Hohmann(1.0, 1.0, 3.0, 1.0);
        var (down1, down2) = DeltaV.Hohmann(1.0, 3.0, 1.0, 1.0);

        Assert.Equal(-up2, down1, 12);
        Assert.Equal(-up1, down2, 12);
    }

    [Fact]
    public void BiEllipticTakesLessThanHohmannOnlyBetweenFarApartOrbits()
    {
        static double Hohmann(double ratio)
        {
            var (first, second) = DeltaV.Hohmann(1.0, 1.0, ratio, 1.0);
            return first + second;
        }

        static double BiElliptic(double ratio, double far)
        {
            var (first, second, third) = DeltaV.BiElliptic(1.0, 1.0, ratio, far, 1.0);
            return Math.Abs(first) + Math.Abs(second) + Math.Abs(third);
        }

        // beyond about 15.6 times any intermediate radius past the final one wins, below about 11.9 none does
        Assert.True(BiElliptic(20.0, 40.0) < Hohmann(20.0));
        Assert.True(BiElliptic(5.0, 1_000.0) > Hohmann(5.0));
    }

    [Fact]
    public void BiEllipticWithTheIntermediateRadiusAtTheFinalOneIsTheHohmann()
    {
        var (first, second, third) = DeltaV.BiElliptic(1.0, 1.0, 4.0, 4.0, 1.0);
        var (hohmann1, hohmann2) = DeltaV.Hohmann(1.0, 1.0, 4.0, 1.0);

        Assert.Equal(hohmann1, first, 12);
        Assert.Equal(hohmann2, second + third, 12);
        // the second ellipse is the circle of radius 4, half of whose period is pi * sqrt(4^3)
        Assert.Equal(TimeOfFlight.Hohmann(1.0, 1.0, 4.0, 1.0), TimeOfFlight.BiElliptic(1.0, 1.0, 4.0, 4.0, 1.0) - (Math.PI * Math.Sqrt(4.0 * 4.0 * 4.0)), 9);
    }

    [Fact]
    public void InclinationChangeOfARightAngleTakesTheSpeedTimesTheRootOfTwo()
    {
        Assert.Equal(7_000.0 * Math.Sqrt(2.0), DeltaV.FromInclinationChange(7_000.0, Math.PI / 2), 9);
        Assert.Equal(0.0, DeltaV.FromInclinationChange(7_000.0, 0.0));
        Assert.Equal(DeltaV.FromInclinationChange(7_000.0, 0.5), DeltaV.FromInclinationChange(7_000.0, -0.5));
    }
}
