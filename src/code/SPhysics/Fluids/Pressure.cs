using System.Numerics;
using System.Runtime.CompilerServices;
using SPhysics.Mechanics;
using SPhysics.Thermodynamics;

namespace SPhysics.Fluids;

/// <summary>Pressure quantity</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Pressure">wikipedia</a></remarks>
public static class Pressure
{
    public const string Name = "pressure";
    public const string DefaultSymbol = "p";
    public const string Dimension = Mass.Dimension + " " + Length.Dimension + "-1 " + Time.Dimension + "-2";

    /// <summary> Pressure as a force distributed over an area. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromForce<N>(N force, N area)
        where N : IDivisionOperators<N, N, N>
        =>
        force / area;

    /// <summary> Hydrostatic pressure of a fluid at rest at the given depth, <c>rho * g * h</c>. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Hydrostatics#Hydrostatic_pressure">wikipedia</a>.
    /// Gauge pressure of an incompressible fluid in a uniform gravity; add the pressure at the surface for the absolute one.
    /// </remarks>
    /// <param name="fluidDensity"> Density of the fluid. </param>
    /// <param name="gravity"> Gravitational acceleration. </param>
    /// <param name="depth"> Depth below the surface. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Hydrostatic<N>(N fluidDensity, N gravity, N depth)
        where N : IMultiplyOperators<N, N, N>
        =>
        fluidDensity * gravity * depth;

    /// <summary> Dynamic pressure of a flowing fluid, its kinetic energy per unit volume, <c>rho * v^2 / 2</c>. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Dynamic_pressure">wikipedia</a>.
    /// The term of the Bernoulli equation beside the static and the <see cref="Hydrostatic{N}"/> pressure; the drag of
    /// <see cref="DragForce.InFluid{N}"/> is the dynamic pressure times the area and the drag coefficient.
    /// </remarks>
    /// <param name="fluidDensity"> Density of the fluid. </param>
    /// <param name="flowVelocity"> Speed of the flow. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Dynamic<N>(N fluidDensity, N flowVelocity)
        where N : INumberBase<N>
        =>
        fluidDensity * flowVelocity * flowVelocity / N.CreateChecked(2);

    /// <summary> Pressure of an ideal gas, <c>p = n * N_A * k * T / V</c>. </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Ideal_gas_law">wikipedia</a>.
    /// The product of the Avogadro and the Boltzmann constant is the molar gas constant <c>R</c>, 8.314 J mol^-1 K^-1.
    /// </remarks>
    /// <param name="amountOfSubstance"> Amount of the gas. </param>
    /// <param name="temperature"> Absolute temperature of the gas. </param>
    /// <param name="volume"> Volume the gas fills. </param>
    /// <param name="avogadroConstant"> Avogadro constant, <see cref="AvogadroConstant.Value"/> in real world. </param>
    /// <param name="boltzmannConstant"> Boltzmann constant, <see cref="BoltzmannConstant.Value"/> in real world. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N IdealGas<N>(N amountOfSubstance, N temperature, N volume, N avogadroConstant, N boltzmannConstant)
        where N : IMultiplyOperators<N, N, N>, IDivisionOperators<N, N, N>
        =>
        amountOfSubstance * avogadroConstant * boltzmannConstant * temperature / volume;

    /// <summary> Pressure at a height in an atmosphere of one temperature, the barometric formula <c>p_0 e^(-h / H)</c>. </summary>
    /// <remarks>
    /// Holds for an ideal gas in a uniform gravity.
    /// <a href="https://en.wikipedia.org/wiki/Barometric_formula">wikipedia</a>
    /// </remarks>
    /// <param name="surfacePressure"> Pressure at the height zero. </param>
    /// <param name="height"> Height above the surface. </param>
    /// <param name="scaleHeight"> Scale height of the atmosphere, above zero, see <see cref="ScaleHeight.FromTemperature{N}"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Barometric<N>(N surfacePressure, N height, N scaleHeight)
        where N : IExponentialFunctions<N>
        =>
        surfacePressure * N.Exp(-height / scaleHeight);

    /// <summary>
    /// Pressure at a height in an atmosphere whose temperature falls evenly with height, the barometric formula
    /// <c>p_0 (1 - Gamma h / T_0)^(T_0 / (Gamma H))</c>.
    /// </summary>
    /// <remarks>
    /// Holds for an ideal gas in a uniform gravity, up to the height where the temperature would fall to zero.
    /// <a href="https://en.wikipedia.org/wiki/Barometric_formula">wikipedia</a>
    /// </remarks>
    /// <param name="surfacePressure"> Pressure at the height zero. </param>
    /// <param name="height"> Height above the surface, at most <c>T_0 / Gamma</c>. </param>
    /// <param name="scaleHeight"> Scale height at the surface temperature, above zero, see <see cref="ScaleHeight.FromTemperature{N}"/>. </param>
    /// <param name="surfaceTemperature"> Temperature at the height zero, above zero. </param>
    /// <param name="lapseRate"> Fall of the temperature with height, not zero, see <see cref="LapseRate"/>. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N Barometric<N>(N surfacePressure, N height, N scaleHeight, N surfaceTemperature, N lapseRate)
        where N : IPowerFunctions<N>
        =>
        surfacePressure * N.Pow(N.One - (lapseRate * height / surfaceTemperature), surfaceTemperature / (lapseRate * scaleHeight));
}
