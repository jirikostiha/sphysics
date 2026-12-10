using Godot;
using SPhysics.CelestialMechanics;

namespace SPhysics.Examples.Examples;

/// <summary> Which regions of space around Earth are ruled by Earth, and where do other things take over? </summary>
internal static class EarthZones
{
    private const double Sun = 1.98841e30, Earth = 5.972e24, Moon = 7.342e22, Au = 1.495978707e11, Km = 1000;

    private static (string Name, double Radius)[] Solve()
    {
        double g = GravitationalConstant.Value;
        double earthRadius = 6.371e6, moonRadius = 1.7374e6;

        // a satellite as dense as the Moon would be torn apart closer than this
        var roche = RocheLimit.RigidFromMasses(moonRadius, Earth, Moon);

        // the orbit that takes exactly one sidereal day
        var geostationary = SemiMajorAxis.FromOrbitalPeriod(Earth, 86164.0905, g);

        var moonOrbit = 3.844e8;

        // where Earth, and not the Sun, dominates a smaller body
        var influence = SphereOfInfluence.FromMasses(Earth, Sun, 1.0 * Au);
        var hill = HillSphere.FromMasses(Earth, Sun, 1.0 * Au, eccentricity: 0.0167);

        return
        [
            ("Earth surface", earthRadius),
            ("Roche limit", roche),
            ("geostationary", geostationary),
            ("Moon", moonOrbit),
            ("sphere of influence", influence),
            ("Hill sphere", hill),
        ];
    }

    public static void Draw(CanvasItem c)
    {
        var zones = Solve();
        var center = new Vector2(300, 320);

        // logarithmic scale: 6 000 km at 20 px, 1.5 million km at 215 px
        float Radius(double meters) => 20 + (float)(Math.Log10(meters / 6.0e6) / Math.Log10(1.5e9 / 6.0e6)) * 195;

        Color[] fills = [new("1a2a4a"), new("1c3c5c"), new("1d4d63"), new("23605f"), new("2e6f55"), new("3b7a4c")];
        for (int i = zones.Length - 1; i >= 0; i--)
            Canvas.Disc(c, center, Radius(zones[i].Radius), Canvas.Back.Lerp(fills[i], 0.9f));

        // every zone is named in a column, joined to its ring by a line
        for (int i = 0; i < zones.Length; i++)
        {
            var radius = Radius(zones[i].Radius);
            Canvas.Ring(c, center, radius, i == zones.Length - 1 ? Canvas.Green : Canvas.Dim, 1.5f);
            var angle = -0.9 + i * 0.36;
            var onRing = center + new Vector2((float)Math.Cos(angle), (float)Math.Sin(angle)) * radius;
            var label = new Vector2(600, 150 + i * 50);
            Canvas.Line(c, onRing, label + new Vector2(-8, -6), Canvas.Dim);
            Canvas.Write(c, label, zones[i].Name, 16);
            Canvas.Write(c, label + new Vector2(0, 20), $"{zones[i].Radius / Km:#,##0} km", 13, Canvas.Dim);
        }

        Canvas.Disc(c, center, 8, Canvas.Blue);
        Canvas.Disc(c, center + new Vector2(Radius(3.844e8), 0), 5, Canvas.Text);
        Canvas.Title(c, "Around the Earth", "Zones around Earth on a logarithmic scale: Roche limit, geostationary orbit, Moon, influence of Earth.");
    }
}
