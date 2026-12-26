using SPhysics.CelestialMechanics;
using SPhysics.Fluids;
using SPhysics.Mechanics;
using SPhysics.Radiation;
using SPhysics.Thermodynamics;
using Xunit;

namespace SPhysics.Tests.Thermodynamics;

public class GasTests
{
    // air of the International Standard Atmosphere at sea level
    private const double AirParticleMass = 0.0289644 / AvogadroConstant.Value;
    private const double SeaLevelPressure = 101_325.0;
    private const double SeaLevelTemperature = 288.15;
    private const double StandardGravity = 9.80665;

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

    [Fact]
    public void MeanAndRootMeanSquareSpeedsFollowTheMostProbableOne()
    {
        double mostProbable = Velocity.MostProbable(300.0, AirParticleMass, BoltzmannConstant.Value);

        Assert.Equal(mostProbable * 2.0 / Math.Sqrt(Math.PI), Velocity.MeanThermal(300.0, AirParticleMass, BoltzmannConstant.Value), 9);
        Assert.Equal(mostProbable * Math.Sqrt(1.5), Velocity.RootMeanSquare(300.0, AirParticleMass, BoltzmannConstant.Value), 9);
    }

    [Fact]
    public void MeanKineticEnergyOfAParticleIsThatOfTheRootMeanSquareSpeed()
    {
        double speed = Velocity.RootMeanSquare(300.0, AirParticleMass, BoltzmannConstant.Value);
        double energy = KineticEnergy.FromTemperature(300.0, BoltzmannConstant.Value);

        Assert.Equal(1.0, KineticEnergy.Linear(AirParticleMass, speed) / energy, 12);
        Assert.Equal(6.2129, energy * 1e21, 4);
    }

    [Fact]
    public void AirAtSeaLevelOfTheStandardAtmosphere()
    {
        Assert.Equal(1.225, Density.IdealGas(SeaLevelPressure, SeaLevelTemperature, AirParticleMass, BoltzmannConstant.Value), 3);
        Assert.Equal(340.3, SpeedOfSound.IdealGas(SeaLevelTemperature, AirParticleMass, 1.4, BoltzmannConstant.Value), 1);
        Assert.Equal(8_434.5, SeaLevelScaleHeight(), 0.5);
    }

    /// <summary> The Loschmidt constant, CODATA 2.686780e25 per cubic metre at 273.15 K and one atmosphere. </summary>
    [Fact]
    public void NumberDensityOfAnIdealGasIsTheLoschmidtConstant()
    {
        Assert.Equal(2.686780, NumberDensity.IdealGas(SeaLevelPressure, 273.15, BoltzmannConstant.Value) / 1e25, 6);
    }

    /// <summary> A molecule of air, 0.37 nm wide, travels about 66 nm between collisions. </summary>
    [Fact]
    public void MeanFreePathInAir()
    {
        double numberDensity = NumberDensity.IdealGas(SeaLevelPressure, 293.15, BoltzmannConstant.Value);

        Assert.Equal(65.7, MeanFreePath.FromNumberDensity(numberDensity, 0.37e-9) * 1e9, 0.5);
    }

    /// <summary> The standard atmosphere has 22 632 Pa at 11 km, under a lapse rate of 6.5 K per kilometre. </summary>
    [Fact]
    public void BarometricPressureAtTheTropopause()
    {
        Assert.Equal(22_632.0, Pressure.Barometric(SeaLevelPressure, 11_000.0, SeaLevelScaleHeight(), SeaLevelTemperature, 0.0065), 1.0);
    }

    [Fact]
    public void BarometricPressureFallsByEOverTheScaleHeight()
    {
        Assert.Equal(SeaLevelPressure / Math.E, Pressure.Barometric(SeaLevelPressure, 8_000.0, 8_000.0), 9);

        // a lapse rate close to zero is an atmosphere of one temperature
        Assert.Equal(SeaLevelPressure / Math.E, Pressure.Barometric(SeaLevelPressure, 8_000.0, 8_000.0, SeaLevelTemperature, 1e-8), 0.1);
    }

    [Fact]
    public void DryAirCoolsByAboutTenKelvinsPerKilometre()
    {
        Assert.Equal(9.77, LapseRate.DryAdiabatic(StandardGravity, 1_004.0) * 1_000.0, 2);
    }

    [Fact]
    public void JeansParameterFromTheMassAgreesWithTheVelocities()
    {
        const double mass = 5.972e24, distance = 6.871e6, temperature = 1_000.0, particleMass = 1.6735e-27;
        double escapeVelocity = EscapeVelocity.FromMass(mass, distance, GravitationalConstant.Value);

        double expected = JeansParameter.FromVelocities(escapeVelocity, Velocity.MostProbable(temperature, particleMass, BoltzmannConstant.Value));

        Assert.Equal(expected, JeansParameter.FromMass(mass, distance, temperature, particleMass, GravitationalConstant.Value, BoltzmannConstant.Value), 9);
        Assert.Equal(expected, JeansParameter.FromMass((float)mass, (float)distance, (float)temperature, (float)particleMass, (float)GravitationalConstant.Value, (float)BoltzmannConstant.Value), 1e-4);
    }

    [Theory]
    [InlineData(300.0)]
    [InlineData(373.15)]
    [InlineData(420.0)]
    public void VaporPressureInvertsTheBoilingPoint(double temperature)
    {
        double pressure = VaporPressure.ClausiusClapeyron(temperature, SeaLevelPressure, 373.15, 40_650.0, MolarGasConstant.Value);

        Assert.Equal(temperature, BoilingPoint.ClausiusClapeyron(pressure, SeaLevelPressure, 373.15, 40_650.0, MolarGasConstant.Value), 9);
    }

    /// <summary> Iron melts at 3 712 K under 98.5 GPa and at about 6 230 K under 330 GPa, on the inner core of the Earth (Anzellini 2013). </summary>
    [Theory]
    [InlineData(98.5e9, 3_712.0)]
    [InlineData(330e9, 6_230.0)]
    public void MeltingPointOfIronRisesWithThePressure(double pressure, double expected)
    {
        Assert.Equal(expected, MeltingPoint.SimonGlatzel(pressure, 98.5e9, 3_712.0, 161.2e9, 1.72), 5.0);
    }

    [Fact]
    public void TransmittanceInvertsTheOpticalDepth()
    {
        Assert.Equal(0.5, Transmittance.FromOpticalDepth(Math.Log(2.0)), 12);
        Assert.Equal(1.7, OpticalDepth.FromTransmittance(Transmittance.FromOpticalDepth(1.7)), 12);
    }

    [Fact]
    public void OpticalDepthIsTheOpacityTimesDensityTimesPath()
    {
        Assert.Equal(3.0, OpticalDepth.FromOpacity(0.01, 1.2, 250.0), 12);
    }

    private static double SeaLevelScaleHeight()
        => ScaleHeight.FromTemperature(SeaLevelTemperature, AirParticleMass, StandardGravity, BoltzmannConstant.Value);

    // 4 / 3 of an integer type is 1
    [Fact]
    public void GreyAtmosphereOpticalDepthOfIntegersIsNotTruncated()
        => Assert.Equal(20, OpticalDepth.GreyAtmosphere(surfaceTemperature: 2, effectiveTemperature: 1));
}
