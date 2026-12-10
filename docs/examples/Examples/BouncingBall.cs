using Godot;
using SPhysics.Mechanics.Collisions;
using SPhysics.Simulation;

namespace SPhysics.Examples.Examples;

/// <summary> A ball dropped from 2 m with a sideways push of 1 m/s: how many times does it bounce before the rebound is lower than 1 cm? </summary>
internal static class BouncingBall
{
    private const double Gravity = 9.81, Radius = 0.1, Step = 0.0005;

    private static (List<(double X, double Y)> Path, List<double> Contacts) Solve()
    {
        (double X, double Y) position = (0, 2), velocity = (1, 0);
        (double X, double Y) gravity = (0, -Gravity);
        var path = new List<(double X, double Y)>();
        var contacts = new List<double>();

        for (int step = 0; ; step++)
        {
            velocity = VelocityVerlet.HalfKick(velocity, gravity, Step);
            position = VelocityVerlet.Drift(position, velocity, Step);
            velocity = VelocityVerlet.HalfKick(velocity, gravity, Step);
            if (step % 80 == 0)
                path.Add(position);

            // the floor is the half-plane y < 0; the ball rests when it comes at it slower than the pull of one step
            if (Bounce.OffPlane(position, velocity, Radius, point: (0.0, 0.0), normal: (0.0, 1.0), restitution: 0.8, restingSpeed: 2 * Gravity * Step) is not { } hit)
                continue;

            (position, velocity) = hit;
            if (velocity.Y <= 0)
                continue;

            contacts.Add(position.X);
            if (velocity.Y * velocity.Y / (2 * Gravity) < 0.01)
                break;
        }

        path.Add(position);
        return (path, contacts);
    }

    public static void Draw(CanvasItem c)
    {
        var (path, contacts) = Solve();
        var origin = new Vector2(60, 470);
        const float k = 150f;
        Vector2 Px((double X, double Y) p) => origin + new Vector2((float)p.X, -(float)p.Y) * k;

        Canvas.Line(c, origin + new Vector2(-30, 0), origin + new Vector2((float)contacts[^1] * k + 60, 0), Canvas.Dim, 2);
        var points = path.Select(Px).ToList();
        for (int i = 0; i < points.Count; i += 4)
            Canvas.Disc(c, points[i], (float)Radius * k, Canvas.Back.Lerp(Canvas.Text, 0.2f + 0.8f * i / points.Count));
        foreach (var x in contacts)
            Canvas.Cross(c, origin + new Vector2((float)x * k, 14), 5, Canvas.Red);

        Canvas.Title(c, "Bouncing ball", "Dropped from 2 m, pushed sideways at 1 m/s: how many bounces until the rebound is under 1 cm?");
        Canvas.Write(c, new Vector2(30, 520), $"{contacts.Count} bounces, restitution 0.8, the ball is drawn every {4 * 80 * Step * 1000:0} ms", 15, Canvas.Dim);
    }
}
