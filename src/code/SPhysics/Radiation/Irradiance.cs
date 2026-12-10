using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry3D;

namespace SPhysics.Radiation;

/// <summary>Irradiance, the radiant flux received per unit area.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Irradiance">wikipedia</a></remarks>
public static class Irradiance
{
    /// <summary>Irradiance (flux density) at a distance from an isotropic source, E = P / (4 pi d^2).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static N FromPower<N>(N power, N distance)
        where N : IFloatingPointConstants<N>
        =>
        power / Sphere.Surface.Area.FromRadius(distance);
}
