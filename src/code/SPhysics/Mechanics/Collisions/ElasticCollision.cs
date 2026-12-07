using System.Numerics;
using System.Runtime.CompilerServices;
using SMath.Geometry2D;
using SMath.Geometry3D;

namespace SPhysics.Mechanics.Collisions;

/// <summary>Elastic collision math for circular bodies in 2D and spherical bodies in 3D.</summary>
/// <remarks><a href="https://en.wikipedia.org/wiki/Elastic_collision">wikipedia</a></remarks>
public static class ElasticCollision
{
    /// <summary>
    /// Resolves an elastic collision between two circular bodies.
    /// A body of infinite mass is immovable, a massless one takes all of the correction and the velocity change.
    /// Both massless or both infinite leave the result undefined, NaN for a floating point type.
    /// Returns null when bodies do not overlap or overlap at the same point.
    /// </summary>
    /// <typeparam name="N"> Number type. </typeparam>
    /// <param name="p1"> Position of body 1. </param>
    /// <param name="v1"> Velocity of body 1. </param>
    /// <param name="m1"> Mass of body 1. <see cref="double.PositiveInfinity"/> for an immovable body. </param>
    /// <param name="r1"> Radius of body 1. </param>
    /// <param name="p2"> Position of body 2. </param>
    /// <param name="v2"> Velocity of body 2. </param>
    /// <param name="m2"> Mass of body 2. <see cref="double.PositiveInfinity"/> for an immovable body. </param>
    /// <param name="r2"> Radius of body 2. </param>
    public static ((N X, N Y) P1, (N X, N Y) V1, (N X, N Y) P2, (N X, N Y) V2)? Resolve<N>(
        (N X, N Y) p1, (N X, N Y) v1, N m1, N r1,
        (N X, N Y) p2, (N X, N Y) v2, N m2, N r2)
        where N : IRootFunctions<N>, IComparisonOperators<N, N, bool>
    {
        var offset = GeometricVector2.Direction.FromCartesian(p1, p2);
        N distance = GeometricVector2.Magnitude.FromCartesian(offset);
        N minDistance = r1 + r2;

        if (distance >= minDistance || distance <= N.Zero)
            return null;

        N nx = offset.X / distance;
        N ny = offset.Y / distance;

        var (share1, share2) = ReducedMass.Shares(m1, m2);

        // 1. Position correction (separation), the lighter body moves more.
        N overlap = minDistance - distance;
        N corr1 = overlap * share1;
        N corr2 = overlap * share2;

        var p1Out = (p1.X - nx * corr1, p1.Y - ny * corr1);
        var p2Out = (p2.X + nx * corr2, p2.Y + ny * corr2);

        // 2. Velocity update (impulse-based elastic collision).
        N velocityAlongNormal = GeometricVector2.DotProduct.FromCartesian(GeometricVector2.Direction.FromCartesian(v1, v2), (nx, ny));

        var v1Out = v1;
        var v2Out = v2;

        // Apply impulse only when bodies are approaching; when already separating keep velocities.
        if (velocityAlongNormal <= N.Zero)
        {
            // the elastic change of the relative velocity, shared by the bodies; the lighter one takes more
            N change = Restitution.NormalVelocityChange(N.One, velocityAlongNormal);
            N change1 = change * share1;
            N change2 = change * share2;

            v1Out = (v1.X + nx * change1, v1.Y + ny * change1);
            v2Out = (v2.X - nx * change2, v2.Y - ny * change2);
        }

        return (p1Out, v1Out, p2Out, v2Out);
    }

    /// <summary>
    /// Resolves an elastic collision between a circular body and an immovable point obstacle.
    /// Returns null when the body does not overlap the obstacle or coincides with it.
    /// </summary>
    /// <typeparam name="N"> Number type. </typeparam>
    /// <param name="position"> Body position. </param>
    /// <param name="velocity"> Body velocity. </param>
    /// <param name="radius"> Body radius. </param>
    /// <param name="obstaclePosition"> Obstacle position (treated as a point). </param>
    public static ((N X, N Y) Position, (N X, N Y) Velocity)? ResolveWithObstacle<N>(
        (N X, N Y) position, (N X, N Y) velocity, N radius,
        (N X, N Y) obstaclePosition)
        where N : IRootFunctions<N>, IComparisonOperators<N, N, bool>
        => Bounce.OffBall(position, velocity, radius, obstaclePosition, N.Zero, N.One, N.Zero);

    /// <summary>
    /// Resolves an elastic collision between two spherical bodies in 3D.
    /// A body of infinite mass is immovable, a massless one takes all of the correction and the velocity change.
    /// Both massless or both infinite leave the result undefined, NaN for a floating point type.
    /// Returns null when bodies do not overlap or overlap at the same point.
    /// </summary>
    /// <typeparam name="N"> Number type. </typeparam>
    /// <param name="p1"> Position of body 1. </param>
    /// <param name="v1"> Velocity of body 1. </param>
    /// <param name="m1"> Mass of body 1. <see cref="double.PositiveInfinity"/> for an immovable body. </param>
    /// <param name="r1"> Radius of body 1. </param>
    /// <param name="p2"> Position of body 2. </param>
    /// <param name="v2"> Velocity of body 2. </param>
    /// <param name="m2"> Mass of body 2. <see cref="double.PositiveInfinity"/> for an immovable body. </param>
    /// <param name="r2"> Radius of body 2. </param>
    public static ((N X, N Y, N Z) P1, (N X, N Y, N Z) V1, (N X, N Y, N Z) P2, (N X, N Y, N Z) V2)? Resolve<N>(
        (N X, N Y, N Z) p1, (N X, N Y, N Z) v1, N m1, N r1,
        (N X, N Y, N Z) p2, (N X, N Y, N Z) v2, N m2, N r2)
        where N : IRootFunctions<N>, IComparisonOperators<N, N, bool>
    {
        var offset = GeometricVector3.Direction.FromCartesian(p1, p2);
        N distance = GeometricVector3.Magnitude.FromCartesian(offset);
        N minDistance = r1 + r2;

        if (distance >= minDistance || distance <= N.Zero)
            return null;

        N nx = offset.X / distance;
        N ny = offset.Y / distance;
        N nz = offset.Z / distance;

        var (share1, share2) = ReducedMass.Shares(m1, m2);

        // 1. Position correction (separation), the lighter body moves more.
        N overlap = minDistance - distance;
        N corr1 = overlap * share1;
        N corr2 = overlap * share2;

        var p1Out = (p1.X - nx * corr1, p1.Y - ny * corr1, p1.Z - nz * corr1);
        var p2Out = (p2.X + nx * corr2, p2.Y + ny * corr2, p2.Z + nz * corr2);

        // 2. Velocity update (impulse-based elastic collision).
        N velocityAlongNormal = GeometricVector3.DotProduct.FromCartesian(GeometricVector3.Direction.FromCartesian(v1, v2), (nx, ny, nz));

        var v1Out = v1;
        var v2Out = v2;

        // Apply impulse only when bodies are approaching; when already separating keep velocities.
        if (velocityAlongNormal <= N.Zero)
        {
            // the elastic change of the relative velocity, shared by the bodies; the lighter one takes more
            N change = Restitution.NormalVelocityChange(N.One, velocityAlongNormal);
            N change1 = change * share1;
            N change2 = change * share2;

            v1Out = (v1.X + nx * change1, v1.Y + ny * change1, v1.Z + nz * change1);
            v2Out = (v2.X - nx * change2, v2.Y - ny * change2, v2.Z - nz * change2);
        }

        return (p1Out, v1Out, p2Out, v2Out);
    }

    /// <summary>
    /// Resolves an elastic collision between a spherical body and an immovable point obstacle in 3D.
    /// Returns null when the body does not overlap the obstacle or coincides with it.
    /// </summary>
    /// <typeparam name="N"> Number type. </typeparam>
    /// <param name="position"> Body position. </param>
    /// <param name="velocity"> Body velocity. </param>
    /// <param name="radius"> Body radius. </param>
    /// <param name="obstaclePosition"> Obstacle position (treated as a point). </param>
    public static ((N X, N Y, N Z) Position, (N X, N Y, N Z) Velocity)? ResolveWithObstacle<N>(
        (N X, N Y, N Z) position, (N X, N Y, N Z) velocity, N radius,
        (N X, N Y, N Z) obstaclePosition)
        where N : IRootFunctions<N>, IComparisonOperators<N, N, bool>
        => Bounce.OffBall(position, velocity, radius, obstaclePosition, N.Zero, N.One, N.Zero);

    /// <summary> Velocities after an elastic head-on collision on a line, with no position correction. </summary>
    /// <remarks>
    /// <see cref="InelasticCollision.HeadOn1D{N}"/> with the restitution 1. A body of infinite mass is immovable and
    /// keeps its velocity, a massless one bounces off the other at its relative velocity reversed and leaves it
    /// undisturbed. Both massless or both infinite leave the result undefined, NaN for a floating point type.
    /// </remarks>
    /// <param name="m1"> Mass of the first body, <see cref="double.PositiveInfinity"/> for an immovable one. </param>
    /// <param name="v1"> Velocity of the first body before the collision. </param>
    /// <param name="m2"> Mass of the second body, <see cref="double.PositiveInfinity"/> for an immovable one. </param>
    /// <param name="v2"> Velocity of the second body before the collision. </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (N V1, N V2) HeadOn1D<N>(N m1, N v1, N m2, N v2)
        where N : INumberBase<N>
        =>
        InelasticCollision.HeadOn1D(m1, v1, m2, v2, N.One);
}
