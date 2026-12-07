using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry3D;
using SPhysics.Fluids;
using SPhysics.Mechanics;

namespace SPhysics;

/// <summary> Physics of a solid cube of uniform density, as members of <see cref="Cube.Region"/>. It is a box with equal edges. </summary>
public static class CubeRegionPhysics
{
    extension(Cube.Region)
    {
        /// <inheritdoc cref="MassFormulas"/>
        public static MassFormulas Mass => default;

        /// <inheritdoc cref="MomentOfInertiaFormulas"/>
        public static MomentOfInertiaFormulas MomentOfInertia => default;

        /// <inheritdoc cref="DragCoefficients"/>
        public static DragCoefficients DragCoefficient => default;
    }

    /// <summary> Mass of a solid cube. </summary>
    public readonly struct MassFormulas
    {
        /// <summary> Mass of a cube of the density and the edge. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromDensity<N>(N density, N edgeLength)
            where N : INumberBase<N>
            => Mass.FromVolume(Cube.Region.Volume.FromEdge(edgeLength), density);
    }

    /// <summary> Moment of inertia of a solid cube about any axis through its centre. </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/List_of_moments_of_inertia">wikipedia</a></remarks>
    public readonly struct MomentOfInertiaFormulas
    {
        /// <summary> A sixth of the mass times the squared edge, the moment of a box with equal edges. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromMass<N>(N mass, N edgeLength)
            where N : INumberBase<N>
            => Cuboid.Region.MomentOfInertia.FromMass(mass, edgeLength, edgeLength, edgeLength).A;

        /// <summary> Moment of inertia of a cube of the density and the edge. </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public N FromDensity<N>(N density, N edgeLength)
            where N : INumberBase<N>
            => FromMass(Cube.Region.Mass.FromDensity(density, edgeLength), edgeLength);
    }

    /// <summary>
    /// Drag coefficients of a cube in real world at the Reynolds number about 10^4, the input of <see cref="DragForce.InFluid{N}"/>
    /// with the area the cube shows to the flow.
    /// </summary>
    /// <remarks><a href="https://en.wikipedia.org/wiki/Drag_coefficient">wikipedia</a></remarks>
    public readonly struct DragCoefficients
    {
        /// <summary> Cube with a face to the flow; the area is the square of the edge. </summary>
        public double FaceOn => 1.05;

        /// <summary> Cube with an edge to the flow, turned by 45 degrees; the area is the edge times the diagonal of a face. </summary>
        public double EdgeOn => 0.80;
    }
}
