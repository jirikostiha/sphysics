using Godot;
using SPhysics.CelestialMechanics;

namespace SPhysics.Examples.Examples;

/// <summary> Which of these bodies can a probe leave when it is launched at 7 km/s from the surface? </summary>
internal static class EscapeVelocity
{
    private const double Launch = 7_000;

    private static (string Name, double Speed, bool Escapes)[] Solve()
    {
        (string Name, double Mass, double Radius)[] bodies =
        [
            ("Moon", 7.342e22, 1.7374e6),
            ("Mars", 6.4171e23, 3.3895e6),
            ("Earth", 5.972e24, 6.371e6),
            ("Jupiter", 1.8982e27, 6.9911e7),
        ];

        return bodies.Select(b =>
        {
            var speed = SPhysics.CelestialMechanics.EscapeVelocity.FromMass(b.Mass, b.Radius, GravitationalConstant.Value);
            return (b.Name, speed, Launch >= speed);
        }).ToArray();
    }

    public static void Draw(CanvasItem c)
    {
        var results = Solve();
        const float left = 180, right = 840, top = 130;
        float X(double metersPerSecond) => left + (right - left) * (float)(Math.Log10(metersPerSecond / 1000) / 2.0);   // 1 to 100 km/s

        foreach (var tick in new[] { 1.0, 10, 100 })
        {
            Canvas.Line(c, new Vector2(X(tick * 1000), 110), new Vector2(X(tick * 1000), 420), Canvas.Faint);
            Canvas.Write(c, new Vector2(X(tick * 1000), 446), $"{tick:0} km/s", 13, Canvas.Dim, HorizontalAlignment.Center);
        }

        for (int i = 0; i < results.Length; i++)
        {
            var (_, speed, escapes) = results[i];
            Canvas.Box(c, left, top + i * 72, X(speed) - left, 38, escapes ? Canvas.Green : Canvas.Red);
        }

        Canvas.Line(c, new Vector2(X(Launch), 110), new Vector2(X(Launch), 420), Canvas.Sun, 2.5f);
        Canvas.Write(c, new Vector2(X(Launch), 102), "probe 7 km/s", 14, Canvas.Sun, HorizontalAlignment.Center);

        for (int i = 0; i < results.Length; i++)
        {
            var (name, speed, _) = results[i];
            var y = top + i * 72;
            Canvas.Write(c, new Vector2(left - 14, y + 27), name, 18, align: HorizontalAlignment.Right);
            Canvas.Write(c, new Vector2(X(speed) + 10, y + 27), $"{speed / 1000:0.0} km/s", 16);
        }

        Canvas.Title(c, "Escape velocity", "Which bodies can a probe leave when launched at 7 km/s? Green: it can, red: it falls back.");
    }
}
