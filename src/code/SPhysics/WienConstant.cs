using SPhysics.Mechanics;
using SPhysics.Thermodynamics;

namespace SPhysics;

/// <summary> Wien's displacement constant, exact as it follows from the exact Planck, Boltzmann and light speed constants. </summary>
/// <remarks><a href="https://physics.nist.gov/cgi-bin/cuu/Value?bwien">CODATA 2018, NIST</a></remarks>
public static class WienConstant
{
    public const string Name = "Wien wavelength displacement law constant";
    public const string DefaultSymbol = "b";
    public const string Dimension = Length.Dimension + " " + Temperature.Dimension;

    /// <summary> Value in m K. </summary>
    public const double Value = 2.897771955e-3;
}
