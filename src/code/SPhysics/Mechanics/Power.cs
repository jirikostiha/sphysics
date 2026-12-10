using System.Numerics;
using System.Runtime.CompilerServices;

namespace SPhysics.Mechanics;

/// <summary>Power quantity</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Power_(physics)">wikipedia</a></remarks>
public static class Power
{
    public const string Name = "power";
    public const string DefaultSymbol = "P";
    public const string Dimension = Mass.Dimension + " " + Length.Dimension + "+2 " + Time.Dimension + "-3";

    /// <summary> Power as work done over a time span. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromWork<N>(N work, N time)
        where N : IDivisionOperators<N, N, N>
        =>
        work / time;

    /// <summary> Power delivered by a force acting on a body moving at the given velocity. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromForce<N>(N force, N velocity)
        where N : IMultiplyOperators<N, N, N>
        =>
        force * velocity;

    /// <summary> Power delivered by a torque acting on a body rotating at the given angular velocity. </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromTorque<N>(N torque, N angularVelocity)
        where N : IMultiplyOperators<N, N, N>
        =>
        torque * angularVelocity;

    /// <summary>Power radiated by a surface, P = emissivity * sigma * A * T^4.</summary>
    /// <param name="area"> Radiating surface area. </param>
    /// <param name="temperature"> Absolute temperature of the surface. </param>
    /// <param name="emissivity"> Emissivity, 1 for a black body. </param>
    /// <param name="stefanBoltzmannConstant"> Stefan-Boltzmann constant, <see cref="Thermodynamics.ThermalRadiation.StefanBoltzmannConstant"/> in real world. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromTemperature<N>(N area, N temperature, N emissivity, N stefanBoltzmannConstant)
        where N : INumberBase<N>
    {
        N squared = temperature * temperature;
        return emissivity * stefanBoltzmannConstant * area * (squared * squared);
    }
}
