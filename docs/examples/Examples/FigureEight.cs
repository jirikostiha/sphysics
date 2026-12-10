using Godot;
using SMath.Geometry2D;
using SPhysics.Gravitation;
using SPhysics.Mechanics;
using SPhysics.Simulation;

namespace SPhysics.Examples.Examples;

/// <summary> Do three equal masses on the figure-eight orbit come back to where they started, and does the integrator keep their energy? </summary>
internal static class FigureEight
{
    private const double Period = 6.32591398;
    private const int Periods = 3;

    private static (List<(double X, double Y)>[] Trails, (double X, double Y)[] Start, (double X, double Y)[] End, double Miss, double[] EnergyError) Solve(int stepsPerPeriod)
    {
        (double X, double Y)[] positions = [(-0.97000436, 0.24308753), (0.97000436, -0.24308753), (0, 0)];
        (double X, double Y)[] velocities = [(0.46620369, 0.43236573), (0.46620369, 0.43236573), (-0.93240737, -0.86473146)];
        (double X, double Y)[] accelerations = new (double, double)[3];
        double[] masses = [1, 1, 1];
        var start = positions.ToArray();

        double Energy() => KineticEnergy.Total<double>(velocities, masses) + GravitationalEnergy.Total<double>(positions, masses, gravitationalConstant: 1.0, softening: 0.0);
        var initialEnergy = Energy();

        var trails = new List<(double X, double Y)>[] { [], [], [] };
        var energyError = new List<double>();
        var end = positions;
        var miss = 0.0;

        for (int step = 1; step <= stepsPerPeriod * Periods; step++)
        {
            VelocityVerlet.StepGravity<double>(positions, velocities, accelerations, masses, gravitationalConstant: 1.0, softening: 0.0, Period / stepsPerPeriod);
            for (int body = 0; body < 3; body++)
                trails[body].Add(positions[body]);
            energyError.Add((Energy() - initialEnergy) / Math.Abs(initialEnergy));

            // after the first period every body should stand where it started
            if (step == stepsPerPeriod)
            {
                end = positions.ToArray();
                for (int body = 0; body < 3; body++)
                    miss = Math.Max(miss, GeometricVector2.Magnitude.FromCartesian(end[body].X - start[body].X, end[body].Y - start[body].Y));
            }
        }

        return (trails, start, end, miss, energyError.ToArray());
    }

    public static void Draw(CanvasItem c)
    {
        var fine = Solve(2400);
        var coarse = Solve(300);
        Color[] colors = [Canvas.Blue, Canvas.Red, Canvas.Green];
        var center = new Vector2(250, 310);
        const float k = 130f;
        Vector2 Px((double X, double Y) p) => center + new Vector2((float)p.X, -(float)p.Y) * k;

        for (int body = 0; body < 3; body++)
        {
            // the trail of the first period, the older part fades into the background
            var points = fine.Trails[body].Take(2400).Where((_, i) => i % 12 == 0).Select(Px).ToList();
            for (int i = 1; i < points.Count; i++)
                Canvas.Line(c, points[i - 1], points[i], Canvas.Back.Lerp(colors[body], 0.25f + 0.75f * i / points.Count), 2.5f);
            Canvas.Ring(c, Px(fine.Start[body]), 10, colors[body], 2);
            Canvas.Disc(c, Px(fine.End[body]), 6, colors[body]);
        }

        // relative error of the total energy over three periods, for two step sizes
        const float left = 540, right = 870, top = 190, bottom = 430;
        var limit = coarse.EnergyError.Max(Math.Abs) * 1.1;
        float X(int i, int count) => left + (right - left) * i / (count - 1);
        float Y(double error) => (top + bottom) / 2 - (float)(error / limit) * (bottom - top) / 2;

        Canvas.Box(c, left, top, right - left, bottom - top, Canvas.Back.Lerp(Canvas.Faint, 0.5f));
        Canvas.Line(c, new Vector2(left, Y(0)), new Vector2(right, Y(0)), Canvas.Dim);
        for (int period = 1; period < Periods; period++)
            Canvas.Dashed(c, new Vector2(left + (right - left) * period / Periods, top), new Vector2(left + (right - left) * period / Periods, bottom), Canvas.Faint);

        foreach (var (series, color) in new[] { (coarse.EnergyError, Canvas.Red), (fine.EnergyError, Canvas.Blue) })
            Canvas.Polyline(c, series.Where((_, i) => i % Math.Max(1, series.Length / 300) == 0).Select((e, i) => new Vector2(X(i, series.Length / Math.Max(1, series.Length / 300)), Y(e))).ToList(), color, 2);

        Canvas.Write(c, new Vector2(left, top - 12), "relative error of the energy, 3 periods", 14);
        Canvas.Write(c, new Vector2(left - 8, Y(limit) + 5), $"{limit:0.0e+0}", 12, Canvas.Dim, HorizontalAlignment.Right);
        Canvas.Write(c, new Vector2(left - 8, Y(0) + 5), "0", 12, Canvas.Dim, HorizontalAlignment.Right);
        Canvas.Write(c, new Vector2(left - 8, Y(-limit) + 5), $"{-limit:0.0e+0}", 12, Canvas.Dim, HorizontalAlignment.Right);
        Canvas.Write(c, new Vector2(left, bottom + 28), $"300 steps per period, up to {coarse.EnergyError.Max(Math.Abs):0.0e+0}", 14, Canvas.Red);
        Canvas.Write(c, new Vector2(right, bottom + 28), $"2400 steps, up to {fine.EnergyError.Max(Math.Abs):0.0e+0}", 14, Canvas.Blue, HorizontalAlignment.Right);

        Canvas.Title(c, "Figure-eight orbit", "Three equal masses on one curve. Rings are the start, dots the position after one period.");
        Canvas.Write(c, new Vector2(30, 520), $"no body is farther than {fine.Miss:0.0e+0} from its start; the energy only oscillates and does not drift", 15, Canvas.Dim);
    }
}
