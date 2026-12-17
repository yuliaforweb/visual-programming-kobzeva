using System.Drawing.Drawing2D;

namespace Lab07_Cafe;

// картинки страв малюємо самі, чужих файлів немає
public static class Pictures
{
    const int S = 100;

    public static Bitmap Make(string kind, Color? sauce = null)
    {
        var bmp = new Bitmap(S, S);
        using (var g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(250, 245, 235));
            switch (kind)
            {
                case "coffee": Cup(g, Color.FromArgb(70, 40, 20), true); break;
                case "tea": Cup(g, Color.FromArgb(190, 120, 40), false); break;
                case "juice": Juice(g); break;
                case "borsch": Bowl(g, Color.FromArgb(170, 20, 30), Color.White); break;
                case "soup": Bowl(g, Color.FromArgb(225, 180, 60), Color.FromArgb(70, 140, 60)); break;
                case "spaghetti": Spaghetti(g, sauce ?? Color.Red); break;
            }
        }
        return bmp;
    }

    static void Cup(Graphics g, Color drink, bool steam)
    {
        g.FillEllipse(Brushes.White, 12, 62, 76, 22);
        g.DrawEllipse(Pens.Gray, 12, 62, 76, 22);
        g.FillRectangle(Brushes.White, 28, 38, 44, 34);
        g.FillEllipse(Brushes.White, 28, 62, 44, 14);
        g.DrawArc(new Pen(Color.Gray, 4), 62, 44, 20, 20, -90, 180);
        g.FillEllipse(Brushes.White, 28, 32, 44, 12);
        using (var b = new SolidBrush(drink))
            g.FillEllipse(b, 31, 34, 38, 8);
        g.DrawEllipse(Pens.Gray, 28, 32, 44, 12);
        if (steam)
        {
            var p = new Pen(Color.Silver, 2);
            for (int i = 0; i < 3; i++)
                g.DrawArc(p, 36 + i * 9, 10, 8, 18, 90, 180);
        }
        else
        {
            // ниточка чайного пакетика
            g.DrawLine(Pens.DarkGray, 50, 36, 56, 18);
            g.FillRectangle(Brushes.Khaki, 53, 10, 8, 9);
        }
    }

    static void Juice(Graphics g)
    {
        var glass = new[] { new Point(28, 25), new Point(72, 25), new Point(66, 85), new Point(34, 85) };
        g.FillPolygon(new SolidBrush(Color.FromArgb(250, 150, 20)), glass);
        g.FillRectangle(Brushes.White, 30, 25, 40, 8);
        g.DrawPolygon(new Pen(Color.Gray, 2), glass);
        g.DrawLine(new Pen(Color.Crimson, 3), 55, 8, 50, 60);
        g.FillEllipse(Brushes.Orange, 62, 15, 22, 22);
        g.DrawEllipse(Pens.DarkOrange, 62, 15, 22, 22);
    }

    static void Bowl(Graphics g, Color soup, Color dots)
    {
        g.FillPie(Brushes.White, 12, 20, 76, 70, 0, 180);
        g.DrawPie(Pens.Gray, 12, 20, 76, 70, 0, 180);
        using (var b = new SolidBrush(soup))
            g.FillEllipse(b, 12, 45, 76, 20);
        g.DrawEllipse(Pens.Gray, 12, 45, 76, 20);
        using (var b = new SolidBrush(dots))
        {
            g.FillEllipse(b, 40, 50, 10, 7);
            g.FillEllipse(b, 58, 52, 6, 5);
            g.FillEllipse(b, 28, 53, 5, 4);
        }
        g.FillEllipse(Brushes.Gray, 30, 84, 40, 6);
    }

    static void Spaghetti(Graphics g, Color sauce)
    {
        g.FillEllipse(Brushes.White, 8, 15, 84, 70);
        g.DrawEllipse(Pens.Gray, 8, 15, 84, 70);
        var pasta = new Pen(Color.FromArgb(235, 205, 110), 3);
        for (int i = 0; i < 6; i++)
            g.DrawArc(pasta, 22 + i * 3, 28 + i * 4, 50 - i * 5, 30, 0, 300);
        using (var b = new SolidBrush(sauce))
            g.FillEllipse(b, 38, 36, 24, 16);
    }
}
