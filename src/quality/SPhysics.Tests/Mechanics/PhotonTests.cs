using SPhysics.Mechanics;
using Xunit;

namespace SPhysics.Tests.Mechanics;

public class PhotonTests
{
    private const double GreenWavelength = 532e-9;

    [Fact]
    public void GreenPhotonCarriesAboutTwoAndAQuarterElectronvolts()
    {
        const double electronvolt = 1.602176634e-19;
        double energy = Energy.FromFrequency(SpeedOfLight.Value / GreenWavelength, PlanckConstant.Value);

        Assert.Equal(2.33, energy / electronvolt, 2);
    }

    [Fact]
    public void PhotonEnergyIsItsMomentumTimesTheSpeedOfLight()
    {
        double energy = Energy.FromFrequency(SpeedOfLight.Value / GreenWavelength, PlanckConstant.Value);
        double momentum = Momentum.FromWavelength(GreenWavelength, PlanckConstant.Value);

        Assert.Equal(1.0, momentum * SpeedOfLight.Value / energy, 12);
    }

    [Fact]
    public void ElectronAtItsDeBroglieWavelengthHasItsMomentum()
    {
        const double electronMass = 9.1093837015e-31, velocity = 1e6;
        double wavelength = PlanckConstant.Value / (electronMass * velocity);

        Assert.Equal(1.0, Momentum.FromWavelength(wavelength, PlanckConstant.Value) / Momentum.FromVelocity(electronMass, velocity), 12);
    }

    [Fact]
    public void GramOfMassIsWorthTwentyOneKilotonsOfTnt()
    {
        const double kilotonOfTnt = 4.184e12;
        double energy = Energy.FromMass(0.001, SpeedOfLight.Value);

        // c^2 = 89 875 517 873 681 764 m^2 s^-2 exactly
        Assert.Equal(89_875_517_873_681.764, energy, 0);
        Assert.InRange(energy / kilotonOfTnt, 21.0, 22.0);
    }
}
