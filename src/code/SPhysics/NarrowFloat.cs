using System.Numerics;

namespace SPhysics;

/// <summary> Tells the floating point types whose range is too narrow for the products inside a formula. </summary>
/// <remarks>
/// <c>m1 * m2</c> of the Sun and the Earth is 1e55 and leaves float even where the result fits. Such a formula is
/// evaluated in double. Reordering the factors would keep it within float, but would truncate every step for an integer type.
/// </remarks>
internal static class NarrowFloat
{
    /// <summary> Whether <typeparamref name="N"/> is <see cref="float"/> or <see cref="Half"/>; a constant for the JIT. </summary>
    public static bool Is<N>()
        where N : INumberBase<N>
        => typeof(N) == typeof(float) || typeof(N) == typeof(Half);
}
