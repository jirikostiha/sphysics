using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

/// <summary> Lagrange points and the Jacobi constant of the circular restricted three-body problem. </summary>
public class ThreeBodyTests
{
    private const double G = 6.6743e-11;
    private const double Earth = 5.972e24;
    private const double Moon = 7.342e22;
    private const double EarthMoon = 3.844e8;
    private const double Sun = 1.989e30;
    private const double SunEarth = 1.496e11;
    // share of the Moon in the mass of the pair, and the squared angular velocity of the pair
    private const double Mu = Moon / (Earth + Moon);
    private const double Spin = G * (Earth + Moon) / (EarthMoon * EarthMoon * EarthMoon);

    public static TheoryData<int> Points => [1, 2, 3, 4, 5];

    [Theory]
    [MemberData(nameof(Points))]
    public void AtEveryPointThePullsAndTheCentrifugalForceCancel(int point)
    {
        var (x, y) = Point(point, Earth, Moon, EarthMoon);

        // in the rotating frame, from the barycenter: the Earth at -Mu * R, the Moon at (1 - Mu) * R
        var (ax, ay) = (Spin * x, Spin * y);
        foreach (var (mass, at) in new[] { (Earth, -Mu * EarthMoon), (Moon, (1 - Mu) * EarthMoon) })
        {
            double dx = x - at;
            double r3 = Math.Pow((dx * dx) + (y * y), 1.5);
            ax -= G * mass * dx / r3;
            ay -= G * mass * y / r3;
        }

        double scale = Spin * EarthMoon;
        Assert.Equal(0.0, ax, 1e-9 * scale);
        Assert.Equal(0.0, ay, 1e-9 * scale);
    }

    [Fact]
    public void EarthMoonL1AndL2LieWhereTheyAreKnownToBe()
    {
        double earth = -Moon / (Earth + Moon) * EarthMoon;

        // about 326 000 km and 449 000 km from the Earth
        Assert.Equal(326_400e3, LagrangePoint.L1(Earth, Moon, EarthMoon).X - earth, 1_000e3);
        Assert.Equal(448_900e3, LagrangePoint.L2(Earth, Moon, EarthMoon).X - earth, 1_000e3);
    }

    [Fact]
    public void SunEarthL1LiesAMillionAndAHalfKilometresFromTheEarth()
    {
        double earth = Sun / (Sun + Earth) * SunEarth;

        Assert.Equal(1.5e9, earth - LagrangePoint.L1(Sun, Earth, SunEarth).X, 0.01e9);
        Assert.Equal(1.5e9, LagrangePoint.L2(Sun, Earth, SunEarth).X - earth, 0.01e9);
    }

    [Fact]
    public void L4AndL5MakeEquilateralTrianglesWithTheMasses()
    {
        foreach (var (x, y) in new[] { LagrangePoint.L4(Earth, Moon, EarthMoon), LagrangePoint.L5(Earth, Moon, EarthMoon) })
        {
            Assert.Equal(EarthMoon, Math.Sqrt(Math.Pow(x + (Mu * EarthMoon), 2) + (y * y)), 1e-6);
            Assert.Equal(EarthMoon, Math.Sqrt(Math.Pow(x - ((1 - Mu) * EarthMoon), 2) + (y * y)), 1e-6);
        }
    }

    [Fact]
    public void EqualMassesHaveL1AtTheBarycenter()
    {
        Assert.Equal(0.0, LagrangePoint.L1(1.0, 1.0, 1.0).X, 12);
        Assert.Equal(-LagrangePoint.L2(1.0, 1.0, 1.0).X, LagrangePoint.L3(1.0, 1.0, 1.0).X, 12);
    }

    [Fact]
    public void MasslessSecondBodyHasL1AndL2OnItAndL3Opposite()
    {
        Assert.Equal(1.0, LagrangePoint.L1(1.0, 0.0, 1.0).X, 12);
        Assert.Equal(1.0, LagrangePoint.L2(1.0, 0.0, 1.0).X, 12);
        Assert.Equal(-1.0, LagrangePoint.L3(1.0, 0.0, 1.0).X, 12);
    }

    [Fact]
    public void JacobiConstantAtRestInL4IsThreeLessMuTimesOneLessMu()
    {
        var (x, y) = LagrangePoint.L4(Earth, Moon, EarthMoon);

        double jacobi = JacobiConstant.FromStateVectors(Earth, Moon, EarthMoon, (x, y, 0.0), (0.0, 0.0, 0.0), G);

        Assert.Equal(Spin * EarthMoon * EarthMoon * (3 - (Mu * (1 - Mu))), jacobi, 1e-9 * jacobi);
    }

    [Fact]
    public void JacobiConstantFallsByTheSquareOfTheSpeed()
    {
        var position = (X: 1e8, Y: 2e8, Z: 3e7);

        double atRest = JacobiConstant.FromStateVectors(Earth, Moon, EarthMoon, position, (0.0, 0.0, 0.0), G);
        double moving = JacobiConstant.FromStateVectors(Earth, Moon, EarthMoon, position, (300.0, -400.0, 0.0), G);

        Assert.Equal(atRest - 250_000.0, moving, 1e-6 * atRest);
    }

    private static (double X, double Y) Point(int point, double mass1, double mass2, double distance) => point switch
    {
        1 => LagrangePoint.L1(mass1, mass2, distance),
        2 => LagrangePoint.L2(mass1, mass2, distance),
        3 => LagrangePoint.L3(mass1, mass2, distance),
        4 => LagrangePoint.L4(mass1, mass2, distance),
        _ => LagrangePoint.L5(mass1, mass2, distance),
    };

    [Fact]
    public void SinglePrecisionJacobiConstantOfAFarBinaryIsNotOverflowed()
    {
        // two suns 50 astronomical units apart: the cube of the distance is beyond the range of a float
        const float mass = 1.98847e30f, distance = 7.4798e12f;
        const double gravitationalConstant = 6.6743e-11;

        float single = JacobiConstant.FromStateVectors(mass, mass, distance, (3.0e12f, 4.0e12f, 0f), (1.0e3f, 0f, 0f), (float)gravitationalConstant);
        double expected = JacobiConstant.FromStateVectors(1.98847e30, 1.98847e30, 7.4798e12, (3.0e12, 4.0e12, 0), (1.0e3, 0, 0), gravitationalConstant);

        Assert.Equal(1.0, single / expected, 4);
    }
}
