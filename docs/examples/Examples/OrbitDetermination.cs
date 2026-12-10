using Godot;
using GodotSharpSome.Drawing2D;
using SMath.Geometry2D;
using SPhysics;
using SPhysics.CelestialMechanics;

namespace SPhysics.Examples.Examples;

/// <summary> A satellite is tracked at one moment: position and velocity. What is its orbit, and where is it going? </summary>
internal static class OrbitDetermination
{
    private const double M = 5.972e24, EarthRadius = 6.371e6;

    /// <summary> The quantities of the picture; every name is the label in the picture. </summary>
    private sealed record Orbit(
        (double X, double Y) r_, (double X, double Y) v_,
        double a, double b, double e, double ω, double ν, double E,
        double q, double Q, double r, double v, double vr, double vt, double γ,
        (double X, double Y)[] path);

    private static Orbit Solve()
    {
        double G = GravitationalConstant.Value;

        // what the radar measured: position and velocity relative to the center of Earth
        (double X, double Y) position = (2_677_848, 15_186_832);
        (double X, double Y) velocity = (-4_043, 4_510);

        // the orbit
        var (a, e, ω, ν) = OrbitalElements.FromStateVectors(position, velocity, M, G);
        var b = a * Ellipse.AxisRatio.FromEccentricity(e);
        var p = SemiLatusRectum.FromSemiMajorAxis(a, e);
        var q = Apsis.Pericenter(a, e);
        var Q = Apsis.Apocenter(a, e);
        var E = EccentricAnomaly.FromTrueAnomaly(ν, e);

        // the motion now
        var r = GeometricVector2.Magnitude.FromCartesian(position);
        var v = GeometricVector2.Magnitude.FromCartesian(velocity);
        var vr = OrbitalVelocity.Radial(M, p, e, ν, G);
        var vt = OrbitalVelocity.Transverse(M, p, e, ν, G);
        var γ = FlightPathAngle.FromTrueAnomaly(e, ν);

        // where it will be during the next 12 hours
        var path = Enumerable.Range(0, 13)
            .Select(hour => OrbitalStateVectors.FromStateVectors(position, velocity, hour * 3600.0, M, G).Position)
            .ToArray();

        return new(position, velocity, a, b, e, ω, ν, E, q, Q, r, v, vr, vt, γ, path);
    }

    public static void Draw(CanvasItem c)
    {
        var s = Solve();

        // the plane in meters, the focus (center of Earth) in the origin, the pericenter in the direction u
        (double X, double Y) u = (Math.Cos(s.ω), Math.Sin(s.ω)), w = (-Math.Sin(s.ω), Math.Cos(s.ω));
        (double X, double Y) At((double X, double Y) origin, double alongU, double alongW)
            => (origin.X + alongU * u.X + alongW * w.X, origin.Y + alongU * u.Y + alongW * w.Y);
        var center = At((0, 0), -s.a * s.e, 0);
        var onCircle = At(center, s.a * Math.Cos(s.E), s.a * Math.Sin(s.E));

        // fit the auxiliary circle, which contains the orbit, into the picture
        double reach = s.a;
        double left = center.X - reach, right = center.X + reach, bottom = center.Y - reach, top = center.Y + reach;
        var scale = 0.86 * Math.Min(790 / (right - left), 440 / (top - bottom));
        var focus = new Vector2(55 + (float)((-left) * scale) + (float)(790 - (right - left) * scale) / 2,
                                96 + (float)(top * scale) + (float)(440 - (top - bottom) * scale) / 2);
        Vector2 Px((double X, double Y) point) => focus + new Vector2((float)point.X, -(float)point.Y) * (float)scale;
        Vector2 Direction(double angle) => new((float)Math.Cos(angle), -(float)Math.Sin(angle));
        var satellite = Px(s.r_);

        // the orbit and the circle of radius a around its center, that carries the eccentric anomaly
        var tilt = (float)-s.ω;
        c.DrawEllipseRegion(Px(center), (float)(s.a * scale), (float)(s.b * scale), tilt, new Color(Canvas.Blue, 0.07f));
        Canvas.Ring(c, Px(center), (float)(s.a * scale), Canvas.Faint.Lerp(Canvas.Dim, 0.6f), 1.2f);
        Canvas.Ellipse(c, Px(center), (float)(s.a * scale), (float)(s.b * scale), tilt, Canvas.Blue, 2.5f);
        Canvas.Disc(c, focus, (float)(EarthRadius * scale), new Color("14304f"));
        Canvas.Ring(c, focus, (float)(EarthRadius * scale), Canvas.Blue, 1.5f);

        // the line of apsides and the minor axis
        Canvas.Dashed(c, Px(At((0, 0), s.q, 0)), Px(At((0, 0), -s.Q, 0)), Canvas.Dim, 1.2f);
        Canvas.Line(c, Px(center), Px(At(center, 0, s.b)), Canvas.Dim, 1.2f);
        Canvas.Write(c, (Px(center) + Px(At(center, 0, s.b))) / 2 + Direction(s.ω - Math.PI / 2) * 11, "b", 17, Canvas.Dim, HorizontalAlignment.Center, Upright(s.ω + Math.PI / 2), VerticalAlignment.Center);

        // the semi-major axis a, the pericenter distance q and the apocenter distance Q as dimensions
        Dimension(c, Px(center), Px(At(center, -s.a, 0)), -24, "a", Canvas.Text);
        Dimension(c, focus, Px(At((0, 0), s.q, 0)), 22, "q", Canvas.Text);
        Dimension(c, focus, Px(At((0, 0), -s.Q, 0)), 24, "Q", Canvas.Text);

        // the eccentric anomaly E: the satellite carried up to the circle
        Canvas.Dashed(c, satellite, Px(onCircle), Canvas.Dim, 1.2f);
        Canvas.Line(c, Px(center), Px(onCircle), Canvas.Dim, 1.2f);
        Canvas.Disc(c, Px(onCircle), 4, Canvas.Dim);
        Arc(c, Px(center), 70, s.ω, s.E, Canvas.Text);
        Label(c, Px(center) + Direction(s.ω + s.E / 2) * 88, "E");

        // the angles at the focus: ω from the reference axis to the pericenter, ν from the pericenter to the satellite
        Canvas.Dashed(c, focus, focus + new Vector2(110, 0), Canvas.Dim, 1.2f);
        var turn = s.ω > Math.PI ? s.ω - 2 * Math.PI : s.ω;
        Arc(c, focus, 84, 0, turn, Canvas.Text);
        Label(c, focus + Direction(turn / 2) * 102, "ω");
        Arc(c, focus, 66, s.ω, s.ν, Canvas.Text);
        Label(c, focus + Direction(s.ω + s.ν / 2) * 84, "ν");

        // the distance r
        Canvas.Line(c, focus, satellite, Canvas.Text, 1.5f);
        Canvas.Write(c, focus + (satellite - focus) * 0.8f + Direction(s.ω + s.ν + Math.PI / 2) * 13, "r", 17, Canvas.Text, HorizontalAlignment.Center,
            Upright(s.ω + s.ν), VerticalAlignment.Center);

        // the position after each of the next 12 hours
        foreach (var hour in s.path.Skip(1))
            Canvas.Disc(c, Px(hour), 3.5f, Canvas.Text);

        // the velocity v and its radial vr and transverse vt components
        var θ = s.ω + s.ν;
        var radial = Direction(θ);
        var transverse = Direction(θ + Math.PI / 2);
        var velocity = new Vector2((float)s.v_.X, -(float)s.v_.Y).Normalized();
        const float k = 0.022f;
        Canvas.Arrow(c, satellite, satellite + radial * (float)s.vr * k, Canvas.Red, 2, 9);
        Canvas.Arrow(c, satellite, satellite + transverse * (float)s.vt * k, Canvas.Green, 2, 9);
        Canvas.Arrow(c, satellite, satellite + velocity * (float)s.v * k, Canvas.Sun, 3);
        Label(c, satellite + radial * ((float)s.vr * k + 14), "vr", Canvas.Red);
        Label(c, satellite + transverse * ((float)s.vt * k + 16), "vt", Canvas.Green);
        Label(c, satellite + velocity * ((float)s.v * k + 14) + new Vector2(0, -2), "v", Canvas.Sun);

        // the flight path angle γ between the velocity and the local horizontal
        var horizontalAngle = θ + Math.PI / 2;
        Arc(c, satellite, 52, horizontalAngle, s.γ, Canvas.Text);
        Label(c, satellite + Direction(horizontalAngle + s.γ / 2) * 68, "γ");

        Canvas.Disc(c, satellite, 6, Canvas.Sun);
        Canvas.Write(c, focus, "M", 18, Canvas.Text, HorizontalAlignment.Center, 0, VerticalAlignment.Center);
        Canvas.Write(c, new Vector2(30, 40), "Orbit from a state vector", 26);
    }

    /// <summary> Reads left to right: a text along a line is turned by the angle of the line, never upside down. </summary>
    private static float Upright(double angle)
    {
        var screen = -angle;
        while (screen > Math.PI / 2) screen -= Math.PI;
        while (screen <= -Math.PI / 2) screen += Math.PI;
        return (float)screen;
    }

    private static void Label(CanvasItem c, Vector2 at, string text, Color? color = null)
        => Canvas.Write(c, at, text, 18, color ?? Canvas.Text, HorizontalAlignment.Center, 0, VerticalAlignment.Center);

    /// <summary> Circular arc of a mathematical angle: from the start by the sweep, counterclockwise. </summary>
    private static void Arc(CanvasItem c, Vector2 center, float radius, double start, double sweep, Color color)
        => Canvas.Polyline(c, Enumerable.Range(0, 41)
            .Select(i => center + new Vector2((float)Math.Cos(start + sweep * i / 40), -(float)Math.Sin(start + sweep * i / 40)) * radius).ToList(), color, 1.5f);

    /// <summary> Length between two points, drawn beside them with arrows at both ends and the name turned along it. </summary>
    private static void Dimension(CanvasItem c, Vector2 from, Vector2 to, float offset, string name, Color color)
    {
        var d = (to - from).Normalized();
        var n = new Vector2(-d.Y, d.X);
        Canvas.Line(c, from, from + n * offset, Canvas.Dim, 1);
        Canvas.Line(c, to, to + n * offset, Canvas.Dim, 1);
        Canvas.Arrow(c, from + n * offset + d * 6, to + n * offset - d * 6, color, 1.5f, 8);
        Canvas.Arrow(c, to + n * offset - d * 6, from + n * offset + d * 6, color, 1.5f, 8);
        var angle = Math.Atan2(-(to - from).Y, (to - from).X);
        Canvas.Write(c, (from + to) / 2 + n * (offset + Math.Sign(offset) * 12), name, 17, color, HorizontalAlignment.Center, Upright(angle), VerticalAlignment.Center);
    }
}
