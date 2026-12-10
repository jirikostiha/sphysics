using Godot;
using SPhysics.CelestialMechanics;

namespace SPhysics.Examples.Examples;

/// <summary> How does a spacecraft get from the orbit of Earth to the orbit of Mars with the least fuel, and when does it leave? </summary>
internal static class HohmannTransfer
{
    private const double Sun = 1.98841e30, Au = 1.495978707e11, Day = 86400;

    private static (double Dv1, double Dv2, double Days, double Lead, double Eccentricity, double TransferAxis, double Mars) Solve()
    {
        double g = GravitationalConstant.Value;
        double earth = 1.0 * Au, mars = 1.524 * Au;

        // the transfer ellipse touches both orbits
        var axis = SemiMajorAxis.FromApses(earth, mars);
        var eccentricity = (mars - earth) / (mars + earth);

        // burn at the perihelion of the transfer to leave Earth, at its aphelion to join Mars
        var dv1 = OrbitalVelocity.VisViva(Sun, earth, axis, g) - OrbitalVelocity.Circular(Sun, earth, g);
        var dv2 = OrbitalVelocity.Circular(Sun, mars, g) - OrbitalVelocity.VisViva(Sun, mars, axis, g);

        // half an orbit of the transfer, in which Mars moves on; it must wait that far ahead of Earth at the start
        var flight = OrbitalPeriod.FromSemiMajorAxis(Sun, axis, g) / 2;
        var marsMotion = MeanMotion.FromOrbitalPeriod(OrbitalPeriod.FromSemiMajorAxis(Sun, mars, g));
        var lead = Math.PI - marsMotion * flight;

        return (dv1, dv2, flight / Day, lead, eccentricity, axis, mars);
    }

    public static void Draw(CanvasItem c)
    {
        var (dv1, dv2, days, lead, e, axis, mars) = Solve();
        double g = GravitationalConstant.Value;

        const float k = 150f;                        // pixels per AU
        var sun = new Vector2(450, 300);
        Vector2 Px(double radius, double angle) => sun + new Vector2((float)(radius / Au * Math.Cos(angle)), -(float)(radius / Au * Math.Sin(angle))) * k;

        // orbits of Earth and Mars, the whole transfer ellipse faint and the flown half bright
        Canvas.Ring(c, sun, k, Canvas.Faint, 2);
        Canvas.Ring(c, sun, (float)(mars / Au) * k, Canvas.Faint, 2);
        Canvas.Ellipse(c, sun + new Vector2(-(float)(axis * e / Au) * k, 0), (float)(axis / Au) * k, (float)(axis * Math.Sqrt(1 - e * e) / Au) * k, 0, Canvas.Faint, 2);

        var flown = new List<Vector2>();
        for (int i = 0; i <= 200; i++)
        {
            var (x, y) = OrbitalStateVectors.FromEccentricAnomaly(axis, e, Math.PI * i / 200);
            flown.Add(sun + new Vector2((float)(x / Au), -(float)(y / Au)) * k);
        }
        Canvas.Polyline(c, flown, Canvas.Blue, 3);

        // Earth leaves at angle 0 with Mars ahead by the lead; on arrival Mars is opposite and Earth has gone around 259 days
        double earthAngleAtArrival = MeanMotion.FromOrbitalPeriod(OrbitalPeriod.FromSemiMajorAxis(Sun, 1.0 * Au, g)) * days * 86400;
        Canvas.Dashed(c, sun, Px(1.0 * Au, 0), Canvas.Dim);
        Canvas.Dashed(c, sun, Px(mars, lead), Canvas.Dim);
        Canvas.Ring(c, sun, 56, Canvas.Dim, 1);
        var arc = new List<Vector2>();
        for (int i = 0; i <= 30; i++)
            arc.Add(Px(0.33 * Au, lead * i / 30));
        Canvas.Polyline(c, arc, Canvas.Dim, 1.5f);
        Canvas.Write(c, Px(0.52 * Au, lead / 2) + new Vector2(0, 4), $"{lead * 180 / Math.PI:0.0}°", 14, Canvas.Dim, HorizontalAlignment.Center);

        Canvas.Disc(c, Px(1.0 * Au, 0), 7, Canvas.Green);
        Canvas.Disc(c, Px(mars, lead), 6, Canvas.Red);
        Canvas.Ring(c, Px(1.0 * Au, earthAngleAtArrival), 7, Canvas.Green, 2);
        Canvas.Ring(c, Px(mars, Math.PI), 6, Canvas.Red, 2);

        // the two burns, along the velocity
        Canvas.Arrow(c, Px(1.0 * Au, 0), Px(1.0 * Au, 0) + new Vector2(0, -(float)(dv1 / 1000) * 9), Canvas.Sun);
        Canvas.Arrow(c, Px(mars, Math.PI), Px(mars, Math.PI) + new Vector2(0, (float)(dv2 / 1000) * 9), Canvas.Sun);
        Canvas.Write(c, Px(1.0 * Au, 0) + new Vector2(16, -26), $"burn 1: {dv1 / 1000:0.00} km/s", 14, Canvas.Sun);
        Canvas.Write(c, Px(mars, Math.PI) + new Vector2(-16, 40), $"burn 2: {dv2 / 1000:0.00} km/s", 14, Canvas.Sun, HorizontalAlignment.Right);

        Canvas.Disc(c, sun, 9, Canvas.Sun);
        Canvas.Title(c, "Earth to Mars", "Hohmann transfer: two burns on the transfer ellipse. Dots leave, rings arrive.");
        Canvas.Write(c, new Vector2(30, 500), $"flight {days:0} days", 17);
        Canvas.Write(c, new Vector2(30, 526), $"total {(dv1 + dv2) / 1000:0.00} km/s, Mars must lead Earth by {lead * 180 / Math.PI:0.0}° at the start", 17);
    }
}
