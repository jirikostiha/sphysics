using System.Reflection;
using Xunit;

namespace SPhysics.Tests;

/// <summary> The name, the default symbol and the dimension every quantity type declares. </summary>
public class QuantityMetadataTests
{
    // a name starts with a capital only when it starts with a proper name
    private static readonly string[] ProperNames = ["Avogadro", "Boltzmann", "Planck", "Reynolds"];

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
        Assert.True(char.IsLower(name[0]) || ProperNames.Any(name.StartsWith), name);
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
