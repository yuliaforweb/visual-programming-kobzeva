using System.Drawing.Drawing2D;

namespace Lab06_BirdAnimation;

// Пташка з кольорових фігур. Усі точки задані відносно базової точки (x0, y0),
// яка лежить приблизно в центрі тулуба, і множаться на масштаб.
public static class Bird
{
    // межі пташки без масштабу (відносно базової точки), крила розведені
    public const float Left = -83, Right = 77, Top = -96, Bottom = 82;

    static PointF[] Place(int x, int y, float s, params float[] p)
    {
        var res = new PointF[p.Length / 2];
        for (int i = 0; i < res.Length; i++)
            res[i] = new PointF(x + p[2 * i] * s, y + p[2 * i + 1] * s);
        return res;
    }

    static void Fill(Graphics g, Pen pen, Brush brush, PointF[] pts)
    {
        g.FillPolygon(brush, pts);
        g.DrawPolygon(pen, pts);
    }

    // flap від -1 (крила опущені) до 1 (крила розведені)
    public static void DrawBird(Graphics g, int x, int y, float scale, float flap = 0)
    {
        using var pen = new Pen(Color.Black, Math.Max(1f, scale));
        using var bodyBrush = new HatchBrush(HatchStyle.Percent75, Color.Purple, Color.Magenta);
        using var wingBrush = new HatchBrush(HatchStyle.LightUpwardDiagonal, Color.Pink, Color.LightPink);
        using var tailBrush = new HatchBrush(HatchStyle.SmallGrid, Color.Magenta, Color.Plum);
        using var headBrush = new SolidBrush(Color.LightYellow);
        using var beakBrush = new SolidBrush(Color.Gold);

        float up = -15 * flap;   // зсув кінчика верхнього крила
        float down = 10 * flap;  // зсув кінчика нижнього крила

        // верхнє крило
        Fill(g, pen, wingBrush, Place(x, y, scale, -19, -40, 52, -80 + up, 58, -65 + up, 55, -45, 49, -30));

        // нижнє крило
        Fill(g, pen, wingBrush, Place(x, y, scale, -39, -9, -66, 65 + down, -47, 70 + down, -27, 62, -12, 50));

        // хвіст
        Fill(g, pen, tailBrush, Place(x, y, scale, -50, -42, -81, -35, -80, -47, -72, -62, -60, -70, -40, -72, -42, -57));

        // тулуб
        Fill(g, pen, bodyBrush, Place(x, y, scale, -50, -42, 49, -30, 8, 41, -12, 50));

        // дзьоб
        Fill(g, pen, beakBrush, Place(x, y, scale, 51, 48, 60, 40, 77, 49, 62, 52));

        // голова
        var head = new RectangleF(x + 4 * scale, y - 8 * scale, 60 * scale, 60 * scale);
        g.FillEllipse(headBrush, head);
        g.DrawEllipse(pen, head);

        // око
        var eye = new RectangleF(x + 33 * scale, y + 22 * scale, 16 * scale, 16 * scale);
        g.FillEllipse(Brushes.White, eye);
        g.DrawEllipse(pen, eye);
        g.FillEllipse(Brushes.Black, x + 37 * scale, y + 26 * scale, 8 * scale, 8 * scale);
    }
}
