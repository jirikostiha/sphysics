using SPhysics.Mechanics;
using SPhysics.Radiation;
using SPhysics.Thermodynamics;
using Xunit;

namespace SPhysics.Tests.Thermodynamics;

public class ThermalRadiationTests
{
    [Fact]
    public void PowerFollowsTheFourthPowerOfTheTemperature()
    {
        Assert.Equal(0.5 * 2.0 * 3.0 * 16.0, Power.FromTemperature(3.0, 2.0, 0.5, 2.0), 12);
        Assert.Equal(16.0 * Power.FromTemperature(1.0, 1.0, 1.0, 1.0), Power.FromTemperature(1.0, 2.0, 1.0, 1.0), 12);
    }

    [Fact]
    public void TemperatureFromPowerInvertsThePower()
    {
        var power = Power.FromTemperature(4.0, 300.0, 0.9, ThermalRadiation.StefanBoltzmannConstant);

        Assert.Equal(300.0, Temperature.FromPower(power, 4.0, 0.9, ThermalRadiation.StefanBoltzmannConstant), 9);
    }

    [Fact]
    public void IrradianceFallsWithTheSquareOfTheDistance()
    {
        Assert.Equal(1.0, Irradiance.FromPower(4.0 * Math.PI, 1.0), 12);
        Assert.Equal(0.25, Irradiance.FromPower(4.0 * Math.PI, 2.0), 12);
    }

    [Fact]
    public void SunlightPeaksInVisibleGreen()
    {
        // the photosphere at 5772 K radiates the most at about 502 nm
        var peak = ThermalRadiation.PeakWavelength(5772.0, WienConstant.Value);

        Assert.InRange(peak, 501e-9, 503e-9);
    }

    [Fact]
    public void WienConstantFollowsFromThePlanckBoltzmannAndLightSpeedConstants()
    {
        // b = h * c / (x * k), where x = 4.965114231744276 solves (x - 5) * e^x + 5 = 0
        const double x = 4.965114231744276;

        Assert.Equal(1.0, PlanckConstant.Value * SpeedOfLight.Value / (x * BoltzmannConstant.Value) / WienConstant.Value, 9);
    }
}
