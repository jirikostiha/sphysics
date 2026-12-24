using SPhysics.Mechanics;
using SPhysics.Thermodynamics;

namespace SPhysics;

/// <summary> Molar gas constant, the Boltzmann constant taken over a mole, <c>R = k N_A</c>; exact, as both are. </summary>
/// <remarks> <a href="https://physics.nist.gov/cgi-bin/cuu/Value?r">CODATA 2018, NIST</a> </remarks>
public static class MolarGasConstant
{
    public const string Name = "molar gas constant";
    public const string DefaultSymbol = "R";
    public const string Dimension = Energy.Dimension + " " + AmountOfSubstance.Dimension + "-1 " + Temperature.Dimension + "-1";

    /// <summary> Value in J mol^-1 K^-1. </summary>
    public const double Value = BoltzmannConstant.Value * AvogadroConstant.Value;
}
