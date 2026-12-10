using Godot;
using SMath.Geometry2D;
using SPhysics.Gravitation;

namespace SPhysics.Examples.Examples;

/// <summary> Where between a body of 4 masses and a body of 1 mass do their pulls cancel? </summary>
internal static class PullsCancel
{
    private const double Big = 2.0e30, Small = 0.5e30, Distance = 3.0e11;

    private static double Solve()
    {
        double near = 0, far = Distance;

        for (int i = 0; i < 100; i++)
        {
            var middle = (near + far) / 2;

            // the intensity points to its mass and is negative, so the smaller one is the stronger pull
            if (GravitationalIntensity.Scalar(Big, middle) < GravitationalIntensity.Scalar(Small, Distance - middle))
                near = middle;
            else
                far = middle;
        }

        return near;
    }

    public static void Draw(CanvasItem c)
    {
        var cancel = Solve();
        var big = new Vector2(280, 300);
        var small = big + new Vector2(300, 0);
        const double scale = 300 / Distance;          // pixels per meter
        var reference = GravitationalPotential.FromMass(Big, Distance, GravitationalConstant.Value);
        const int cell = 3, bands = 16;

        for (int px = 0; px < Canvas.Width; px += cell)
            for (int py = 0; py < Canvas.Height; py += cell)
            {
                double x = (px + cell / 2 - big.X) / scale, y = -(py + cell / 2 - big.Y) / scale;
                double rBig = Math.Max(GeometricVector2.Magnitude.FromCartesian(x, y), 0.1 * Distance);
                double rSmall = Math.Max(GeometricVector2.Magnitude.FromCartesian(x - Distance, y), 0.1 * Distance);
                double depth = Math.Sqrt((GravitationalPotential.FromMass(Big, rBig, GravitationalConstant.Value) + GravitationalPotential.FromMass(Small, rSmall, GravitationalConstant.Value)) / reference) / 2.8;
                depth = Math.Floor(Math.Clamp(depth, 0, 1) * bands) / bands;
                Canvas.Box(c, px, py, cell, cell, Color.FromHsv((float)(0.68 - 0.62 * depth), 0.75f, (float)(0.14 + 0.62 * depth)));
            }

        Canvas.Disc(c, big, 14, Canvas.Sun);
        Canvas.Disc(c, small, 8, Canvas.Sun);
        Canvas.Write(c, big + new Vector2(0, 36), "4 M", 14, align: HorizontalAlignment.Center);
        Canvas.Write(c, small + new Vector2(0, 30), "M", 14, align: HorizontalAlignment.Center);
        var mark = big + new Vector2((float)(cancel * scale), 0);
        Canvas.Cross(c, mark, 7, Canvas.Red, 2.5f);
        Canvas.Write(c, mark + new Vector2(0, 30), "pulls cancel", 14, align: HorizontalAlignment.Center);

        Canvas.Title(c, "Gravitational potential", "Where between 4 M and M, 3e11 m apart, do the pulls cancel? Bands are steps of potential depth.");
        Canvas.Write(c, new Vector2(30, 528), $"{cancel:0.000e+0} m from the heavier body, {cancel / Distance * 100:0.0} % of the way", 15);
    }
}
