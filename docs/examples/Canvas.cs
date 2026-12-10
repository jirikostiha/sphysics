using Godot;
using GodotSharpSome.Drawing2D;

namespace SPhysics.Examples;

/// <summary> The few shapes the pictures are made of, all drawn with GodotSharpSome.Drawing2D. </summary>
internal static class Canvas
{
    public const float Width = 900, Height = 560;

    public static readonly Color Back = new("0f1420"), Text = new("e6edf7"), Dim = new("7d8aa3"), Faint = new("222b3f");
    public static readonly Color Sun = new("ffd15c"), Blue = new("5cc8ff"), Red = new("ff7a7a"), Green = new("7dffb0");

    private static readonly Font Font = ThemeDB.FallbackFont;

    public static void Background(CanvasItem c) => Rect(c, new Vector2(Width / 2, Height / 2), Width, Height, Back);

    /// <summary> Axis aligned rectangle given by its top left corner. </summary>
    public static void Box(CanvasItem c, float x, float y, float width, float height, Color color)
        => Rect(c, new Vector2(x + width / 2, y + height / 2), width, height, color);

    /// <summary> Filled disc. </summary>
    public static void Disc(CanvasItem c, Vector2 center, float radius, Color color)
        => c.DrawCircleRegion(center, radius, color);

    /// <summary> Circle outline. </summary>
    public static void Ring(CanvasItem c, Vector2 center, float radius, Color color, float width = 1)
        => c.DrawCircleOutline(center, radius, color, width, antialiased: true);

    /// <summary> Straight line of a width, as a thin rectangle. </summary>
    public static void Line(CanvasItem c, Vector2 a, Vector2 b, Color color, float width = 1)
    {
        var d = b - a;
        if (d.LengthSquared() > 0)
            c.DrawRectangleRegion((a + b) / 2, d.Length(), width, d.Angle(), color);
    }

    /// <summary> Line through the points, the joints rounded. </summary>
    public static void Polyline(CanvasItem c, IReadOnlyList<Vector2> points, Color color, float width = 1)
    {
        for (int i = 1; i < points.Count; i++)
        {
            Line(c, points[i - 1], points[i], color, width);
            Disc(c, points[i], width / 2, color);
        }
    }

    /// <summary> Dashed straight line. </summary>
    public static void Dashed(CanvasItem c, Vector2 a, Vector2 b, Color color, float width = 1, float dash = 8, float space = 6)
    {
        var ends = new List<Vector2>();
        new DashedLine(space, dash).AppendLine(ends, a, b);
        for (int i = 0; i + 1 < ends.Count; i += 2)
            Line(c, ends[i], ends[i + 1], color, width);
    }

    /// <summary> Line with a triangular head at its end. </summary>
    public static void Arrow(CanvasItem c, Vector2 from, Vector2 to, Color color, float width = 2, float head = 11)
    {
        var d = (to - from).Normalized();
        var n = new Vector2(-d.Y, d.X);
        Line(c, from, to - d * head * 0.6f, color, width);
        c.DrawTriangleRegion(to, to - d * head + n * head * 0.45f, to - d * head - n * head * 0.45f, color);
    }

    public static void Triangle(CanvasItem c, Vector2 a, Vector2 b, Vector2 d, Color color)
        => c.DrawTriangleRegion(a, b, d, color);

    /// <summary> Ellipse outline, rotated by an angle. </summary>
    public static void Ellipse(CanvasItem c, Vector2 center, float radiusA, float radiusB, float angle, Color color, float width = 1)
        => c.DrawEllipseOutline(center, radiusA, radiusB, angle, color, width, antialiased: true);

    /// <summary> Cross of two lines. </summary>
    public static void Cross(CanvasItem c, Vector2 p, float size, Color color, float width = 2)
    {
        Line(c, p + new Vector2(-size, -size), p + new Vector2(size, size), color, width);
        Line(c, p + new Vector2(-size, size), p + new Vector2(size, -size), color, width);
    }

    public static void Write(CanvasItem c, Vector2 position, string text, int size = 16, Color? color = null,
        HorizontalAlignment align = HorizontalAlignment.Left, float angle = 0, VerticalAlignment vertical = VerticalAlignment.Bottom)
        => c.DrawString(Font, position, text, angle, align, vertical, size, color ?? Text);

    public static void Title(CanvasItem c, string title, string problem)
    {
        Write(c, new Vector2(30, 40), title, 26);
        Write(c, new Vector2(30, 66), problem, 14, Dim);
    }

    private static void Rect(CanvasItem c, Vector2 center, float width, float height, Color color)
        => c.DrawRectangleRegion(center, width, height, 0, color);
}
