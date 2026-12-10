using Godot;
using SMath.Geometry2D;
using SPhysics.CelestialMechanics;

namespace SPhysics.Examples.Examples;

/// <summary> When does Halley's comet return, how fast is it along the orbit, and what does Kepler's second law say about it? </summary>
internal static class HalleyReturn
{
    private const double Sun = 1.98841e30, Au = 1.495978707e11, Year = 365.25 * 86400;

    private static (double Period, double A, double E, (double X, double Y)[] Orbit, double[] Speeds, double ArealVelocity) Solve()
    {
        double a = 17.834 * Au, e = 0.96714;
        double g = GravitationalConstant.Value;

        var period = OrbitalPeriod.FromSemiMajorAxis(Sun, a, g);

        // the orbit by the eccentric anomaly, the speed at each point by the vis-viva equation
        var orbit = new (double X, double Y)[401];
        var speeds = new double[401];
        for (int i = 0; i <= 400; i++)
        {
            orbit[i] = OrbitalStateVectors.FromEccentricAnomaly(a, e, 2 * Math.PI * i / 400);
            speeds[i] = OrbitalVelocity.VisViva(Sun, GeometricVector2.Magnitude.FromCartesian(orbit[i]), a, g);
        }

        // half of the specific angular momentum is the area the comet sweeps every second
        var position = orbit[0];
        var velocity = OrbitalVelocity.FromEccentricAnomaly(a, e, eccentricAnomaly: 0.0, Sun, g);
        var arealVelocity = SpecificAngularMomentum.FromStateVectors(position, velocity) / 2;

        return (period, a, e, orbit, speeds, arealVelocity);
    }

    public static void Draw(CanvasItem c)
    {
        var (period, a, e, orbit, speeds, arealVelocity) = Solve();
        var g = GravitationalConstant.Value;

        const float k = 21.5f;                       // pixels per AU
        var sun = new Vector2(850, 270);
        Vector2 Px((double X, double Y) p) => sun + new Vector2((float)(p.X / Au) * k, -(float)(p.Y / Au) * k);

        foreach (var radius in new[] { 1.0, 5.2 })
            Canvas.Ring(c, sun, (float)radius * k, Canvas.Faint, 1.5f);

        // equal times, equal areas: the comet sweeps the same area in 4 years at the perihelion and at the aphelion
        var start = orbit[0];
        var velocity = OrbitalVelocity.FromEccentricAnomaly(a, e, 0.0, Sun, g);
        (double X, double Y) At(double years) => OrbitalStateVectors.FromStateVectors(start, velocity, years * Year, Sun, g).Position;
        foreach (var (from, color) in new[] { (-2.0, Canvas.Red), (period / Year / 2 - 2, Canvas.Green) })
        {
            var fan = Enumerable.Range(0, 25).Select(i => Px(At(from + 4.0 * i / 24))).ToArray();
            for (int i = 1; i < fan.Length; i++)
                Canvas.Triangle(c, sun, fan[i - 1], fan[i], Canvas.Back.Lerp(color, 0.45f));
        }

        // the orbit coloured by speed
        var maxSpeed = speeds.Max();
        for (int i = 1; i < orbit.Length; i++)
            Canvas.Line(c, Px(orbit[i - 1]), Px(orbit[i]), Color.FromHsv((float)(0.62 - 0.55 * Math.Sqrt(speeds[i] / maxSpeed)), 0.7f, 1f), 3);

        for (int years = 0; years < 75; years += 5)
        {
            var p = Px(At(years));
            Canvas.Disc(c, p, 4, Canvas.Text);
            if (years % 10 == 0 && years > 0)
            {
                var outward = (p - (sun + new Vector2(-(float)(a * e / Au) * k, 0))).Normalized();
                Canvas.Write(c, p + outward * 22 + new Vector2(0, 5), $"{years} y", 12, Canvas.Dim, HorizontalAlignment.Center);
            }
        }

        Canvas.Write(c, sun + new Vector2(0, 1.0f * k + 18), "Earth", 12, Canvas.Dim, HorizontalAlignment.Center);
        Canvas.Write(c, sun + new Vector2(0, -5.2f * k - 6), "Jupiter", 12, Canvas.Dim, HorizontalAlignment.Center);

        Canvas.Disc(c, sun, 8, Canvas.Sun);
        Canvas.Title(c, "Halley's comet", "Orbit coloured by speed, dots every 5 years, red and green: equal areas in equal times of 4 years.");
        Canvas.Write(c, new Vector2(30, 470), $"returns after       {period / Year:0.0} years", 17);
        Canvas.Write(c, new Vector2(30, 496), $"perihelion speed   {speeds[0] / 1000:0.0} km/s at {a * (1 - e) / Au:0.00} AU", 17);
        Canvas.Write(c, new Vector2(30, 522), $"aphelion speed     {speeds[200] / 1000:0.00} km/s at {a * (1 + e) / Au:0.0} AU", 17);
        Canvas.Write(c, new Vector2(470, 522), $"swept area  {arealVelocity * Year / (Au * Au):0.00} AU² per year", 17);
    }
}
