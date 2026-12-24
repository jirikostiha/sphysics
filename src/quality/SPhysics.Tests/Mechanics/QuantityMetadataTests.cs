using System.Reflection;
using SPhysics.Mechanics;
using Xunit;

namespace SPhysics.Tests.Mechanics;

/// <summary> The name, the default symbol and the dimension every quantity type declares. </summary>
public class QuantityMetadataTests
{
    // a name starts with a capital only when it starts with a proper name
    private static readonly string[] s_properNames = ["Avogadro", "Boltzmann", "Jeans", "Planck", "Reynolds", "Wien"];

    public static TheoryData<string> Quantities()
    {
        var data = new TheoryData<string>();
        foreach (var type in Quantity.Types())
            data.Add(type.Name);
        return data;
    }

    [Theory]
    [MemberData(nameof(Quantities))]
    public void NameIsLowerCaseUnlessAProperName(string quantity)
    {
        string name = Quantity.Constant(quantity, "Name")!;

        Assert.False(string.IsNullOrWhiteSpace(name));
        Assert.True(char.IsLower(name[0]) || s_properNames.Any(name.StartsWith), name);
    }

    [Theory]
    [MemberData(nameof(Quantities))]
    public void DimensionIsDeclared(string quantity)
        => Assert.False(string.IsNullOrWhiteSpace(Quantity.Constant(quantity, "Dimension")));

    [Theory]
    [InlineData(nameof(AngularMomentum), "L", "M L+2 T-1")]
    [InlineData(nameof(AngularVelocity), "ω", "T-1")]
    [InlineData(nameof(Density), "ρ", "M L-3")]
    [InlineData(nameof(Distance), "d", "L")]
    [InlineData(nameof(PotentialEnergy), "U", "M L+2 T-2")]
    public void QuantitiesDeclareTheirSymbolAndDimension(string quantity, string symbol, string dimension)
    {
        Assert.Equal(symbol, Quantity.Constant(quantity, "DefaultSymbol"));
        Assert.Equal(dimension, Quantity.Constant(quantity, "Dimension"));
    }

    private static class Quantity
    {
        // every type of the library that declares a quantity name
        public static IEnumerable<Type> Types()
            => typeof(Energy).Assembly.GetExportedTypes().Where(type => type.GetField("Name", BindingFlags.Public | BindingFlags.Static) is not null);

        public static string? Constant(string quantity, string constant)
            => (string?)typeof(Energy).Assembly.GetExportedTypes().Single(type => type.Name == quantity)
                .GetField(constant, BindingFlags.Public | BindingFlags.Static)?.GetRawConstantValue();
    }
}
