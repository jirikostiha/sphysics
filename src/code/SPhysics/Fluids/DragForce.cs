using System.Numerics;
using SPhysics.Mechanics;

namespace SPhysics.Fluids;

/// <summary>Drag force</summary>
/// <remarks>
/// <a href="https://en.wikipedia.org/wiki/Drag_(physics)">wikipedia</a>
/// <a href="https://en.wikipedia.org/wiki/Drag_equation">wikipedia</a>
/// </remarks>
public static class DragForce
{
    /// <summary> Quadratic drag of a body moving fast through a fluid, the drag equation <c>rho * v^2 * A * Cd / 2</c>. </summary>
    public static N InFluid<N>(N fluidDensity, N flowVelocity, N area, N dragCoefficient)
        where N : INumberBase<N>
        =>
        (N.One / N.CreateTruncating(2)) * fluidDensity * (flowVelocity * flowVelocity) * area * dragCoefficient;

    /// <summary>
    /// Stokes' drag on a ball moving slowly through a viscous fluid, <c>6 * pi * eta * r * v</c>: a linear drag
    /// with the coefficient <c>6 * pi * eta * r</c> of <see cref="Velocity.RetainedUnderLinearDrag{N}"/>.
    /// </summary>
    /// <remarks>
    /// <a href="https://en.wikipedia.org/wiki/Stokes%27_law">wikipedia</a>.
    /// Holds for a Reynolds number well below 1, see <see cref="ReynoldsNumber.FromDynamicViscosity{N}"/>.
    /// </remarks>
    /// <param name="dynamicViscosity"> Dynamic viscosity of the fluid. </param>
    /// <param name="radius"> Radius of the ball. </param>
    /// <param name="flowVelocity"> Velocity of the ball relative to the fluid. </param>
    public static N Stokes<N>(N dynamicViscosity, N radius, N flowVelocity)
        where N : IFloatingPointConstants<N>
        =>
        N.CreateTruncating(6) * N.Pi * dynamicViscosity * radius * flowVelocity;
}
