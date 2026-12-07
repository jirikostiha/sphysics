using SPhysics.CelestialMechanics;
using Xunit;

namespace SPhysics.Tests.CelestialMechanics;

public class MeanLongitudeTests
{
    [Fact]
    public void IsTheInverseOfTheMeanAnomaly()
    {
        var meanLongitude = MeanLongitude.FromMeanAnomaly(1.25, 0.5);

        Assert.Equal(1.75, meanLongitude);
        Assert.Equal(0.5, MeanAnomaly.FromMeanLongitude(1.25, meanLongitude));
    }
}
