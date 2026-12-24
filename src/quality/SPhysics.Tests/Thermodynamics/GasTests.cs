using SPhysics.Mechanics;
using SPhysics.Radiation;
using SPhysics.Thermodynamics;
using Xunit;

namespace SPhysics.Tests.Thermodynamics;

public class GasTests
{
    [Fact]
    public void MolarGasConstantIsTheBoltzmannConstantOverAMole()
    {
        Assert.Equal(8.314462618, MolarGasConstant.Value, 9);
    }

    /// <summary> Nitrogen molecules at 300 K move most often at about 422 m/s. </summary>
    [Fact]
    public void MostProbableSpeedOfNitrogenAtRoomTemperature()
    {
        double particleMass = 0.028 / AvogadroConstant.Value;

        Assert.Equal(422.1, Velocity.MostProbable(300.0, particleMass, BoltzmannConstant.Value), 1);
    }

    [Fact]
    public void JeansParameterIsTheSquaredRatioOfTheVelocities()
    {
        Assert.Equal(9.0, JeansParameter.FromVelocities(6.0, 2.0), 12);
    }

    [Fact]
    public void JeansEscapeFollowsTheTailOfTheMaxwellBoltzmannDistribution()
    {
        // n v0 (1 + λ) e^-λ / (2 sqrt(pi)) for n = 2, v0 = 3, λ = 1
        double expected = 2.0 * 3.0 * 2.0 * Math.Exp(-1.0) / (2.0 * Math.Sqrt(Math.PI));

        Assert.Equal(expected, JeansEscape.FromJeansParameter(2.0, 3.0, 1.0), 12);
        Assert.Equal(0.0, JeansEscape.FromJeansParameter(2.0, 3.0, 1e4));
    }

    /// <summary> Water boils at 373.15 K under one atmosphere and at about 345 K under 33.7 kPa, on the top of Mount Everest. </summary>
    [Theory]
    [InlineData(101_325.0, 373.15)]
    [InlineData(33_700.0, 344.6)]
    public void BoilingPointOfWaterFollowsThePressure(double pressure, double expected)
    {
        Assert.Equal(expected, BoilingPoint.ClausiusClapeyron(pressure, 101_325.0, 373.15, 40_650.0, MolarGasConstant.Value), 0.5);
    }

    /// <summary> The Earth's surface, 288 K over an effective 254 K, takes an optical depth of 0.87; the temperature gives it back. </summary>
    [Fact]
    public void GreyAtmosphereTemperatureInvertsTheOpticalDepth()
    {
        double opticalDepth = OpticalDepth.GreyAtmosphere(288.0, 254.0);

        Assert.Equal(0.870, opticalDepth, 3);
        Assert.Equal(288.0, Temperature.GreyAtmosphere(254.0, opticalDepth), 9);
        Assert.Equal(254.0, Temperature.GreyAtmosphere(254.0, 0.0), 12);
    }
}
