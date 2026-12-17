using System.Data;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace Lab10_Variant27;

// панель з подвійною буферизацією, щоб графік не мерехтів
public class Canvas : Panel
{
    public Canvas()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }
}

public class MainForm : Form
{
    private readonly Canvas canvas = new() { Dock = DockStyle.Fill };
    private readonly MenuStrip menu = new();
    private readonly ToolStripMenuItem miGrid = new("Сітка") { Checked = true, CheckOnClick = true };
    private readonly ToolStripMenuItem miMarks = new("Маркери точок") { Checked = true, CheckOnClick = true };
    private readonly ToolStripMenuItem miValues = new("Підписи значень") { CheckOnClick = true };
    private readonly StatusStrip status = new();
    private readonly ToolStripStatusLabel lblStatus = new();

    // дані: xs - окремі лінії, arr - точки по горизонталі, ys[i, j] - значення
    private double[] xs = Formula.DefaultX;
    private double[] arr = Formula.DefaultA;
    private double[,] ys = new double[0, 0];

    private static readonly Color[] Colors =
    {
        Color.FromArgb(31, 119, 180), Color.FromArgb(214, 39, 40), Color.FromArgb(44, 160, 44),
        Color.FromArgb(255, 127, 14), Color.FromArgb(148, 103, 189), Color.FromArgb(23, 190, 207),
    };

    public MainForm()
    {
        Text = "Графік методами Graphics (варіант 27)";
        ClientSize = new Size(900, 600);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        var file = new ToolStripMenuItem("Файл");
        file.DropDownItems.Add("Відкрити XML (дані ПР8)...", null, (_, _) => OpenXml());
        file.DropDownItems.Add("Дані за замовчуванням", null, (_, _) => { LoadData(Formula.DefaultX, Formula.DefaultA); lblStatus.Text = "Дані пораховано в програмі"; });
        file.DropDownItems.Add("Зберегти як PNG...", null, (_, _) => SavePng());
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add("Вихід", null, (_, _) => Close());
        var view = new ToolStripMenuItem("Вигляд");
        view.DropDownItems.AddRange(new ToolStripItem[] { miGrid, miMarks, miValues });
        menu.Items.AddRange(new ToolStripItem[] { file, view });
        foreach (var mi in new[] { miGrid, miMarks, miValues }) mi.CheckedChanged += (_, _) => canvas.Invalidate();

        status.Items.Add(lblStatus);
        Controls.Add(canvas);
        Controls.Add(menu);
        Controls.Add(status);
        MainMenuStrip = menu;

        canvas.Paint += (_, e) => DrawGraph(e.Graphics, canvas.ClientSize);
        LoadData(Formula.DefaultX, Formula.DefaultA);
        lblStatus.Text = "Дані пораховано в програмі (можна відкрити XML з ПР8)";
    }

    // обчислюємо значення в масив
    private void LoadData(double[] x, double[] a)
    {
        xs = x;
        arr = a;
        ys = new double[x.Length, a.Length];
        for (int i = 0; i < x.Length; i++)
            for (int j = 0; j < a.Length; j++)
                ys[i, j] = Formula.Y(x[i], a[j]);
        canvas.Invalidate();
    }

    private void OpenXml()
    {
        using var dlg = new OpenFileDialog { Filter = "XML файли (*.xml)|*.xml" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try
        {
            var t = new DataTable();
            t.ReadXml(dlg.FileName);
            if (t.Columns.Count < 2 || t.Rows.Count == 0 || t.Columns[0].ColumnName != "x")
                throw new InvalidDataException("у файлі немає таблиці з ПР8 (стовпець x і стовпці a_...)");
            var x = new double[t.Rows.Count];
            var a = new double[t.Columns.Count - 1];
            for (int j = 0; j < a.Length; j++)
                if (!Formula.TryColValue(t.Columns[j + 1].ColumnName, out a[j]))
                    throw new InvalidDataException("не можу прочитати назву стовпця " + t.Columns[j + 1].ColumnName);
            var y = new double[x.Length, a.Length];
            for (int i = 0; i < x.Length; i++)
            {
                x[i] = Convert.ToDouble(t.Rows[i][0], CultureInfo.InvariantCulture);
                for (int j = 0; j < a.Length; j++)
                    y[i, j] = Convert.ToDouble(t.Rows[i][j + 1], CultureInfo.InvariantCulture);
            }
            xs = x; arr = a; ys = y;
            canvas.Invalidate();
            lblStatus.Text = "Дані з файлу: " + dlg.FileName;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не вдалося відкрити файл:\r\n" + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SavePng()
    {
        using var dlg = new SaveFileDialog { Filter = "PNG (*.png)|*.png", FileName = "graph27.png" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        using var bmp = new Bitmap(canvas.Width, canvas.Height);
        using (var g = Graphics.FromImage(bmp)) DrawGraph(g, bmp.Size);
        bmp.Save(dlg.FileName, System.Drawing.Imaging.ImageFormat.Png);
        lblStatus.Text = "Збережено: " + dlg.FileName;
    }

    // "гарний" крок для осі: 1, 2, 5 * 10^n
    private static double NiceStep(double range, int count)
    {
        double raw = range / count;
        double p = Math.Pow(10, Math.Floor(Math.Log10(raw)));
        double f = raw / p;
        double n = f < 1.5 ? 1 : f < 3 ? 2 : f < 7 ? 5 : 10;
        return n * p;
    }

    private void DrawGraph(Graphics g, Size size)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Color.White);
        if (ys.Length == 0 || arr.Length < 2) return;

        // поля навколо області графіка
        int left = 70, right = 130, top = 50, bottom = 55;
        var plot = new Rectangle(left, top, size.Width - left - right, size.Height - top - bottom);
        if (plot.Width < 50 || plot.Height < 50) return;

        // межі осей
        double xMin = arr.Min(), xMax = arr.Max();
        double yLo = ys.Cast<double>().Min(), yHi = ys.Cast<double>().Max();
        double yStep = NiceStep(yHi - yLo, 8);
        double yMin = Math.Floor(yLo / yStep) * yStep, yMax = Math.Ceiling(yHi / yStep) * yStep;
        double xStep = NiceStep(xMax - xMin, 8);
        xMin = Math.Floor(xMin / xStep) * xStep;
        xMax = Math.Ceiling(xMax / xStep) * xStep;

        float PX(double a) => (float)(plot.Left + (a - xMin) / (xMax - xMin) * plot.Width);
        float PY(double y) => (float)(plot.Bottom - (y - yMin) / (yMax - yMin) * plot.Height);

        using var fText = new Font("Segoe UI", 9f);
        using var fTitle = new Font("Segoe UI", 13f, FontStyle.Bold);
        using var gridPen = new Pen(Color.Gainsboro) { DashStyle = DashStyle.Dash };

        g.DrawString("Залежність y від a при різних x", fTitle, Brushes.Black, left, 10);

        // сітка і підписи по осі Y
        for (double v = yMin; v <= yMax + yStep / 2; v += yStep)
        {
            float y = PY(v);
            if (miGrid.Checked) g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
            g.DrawLine(Pens.Black, plot.Left - 4, y, plot.Left, y);
            string s = v.ToString("0.0#", CultureInfo.InvariantCulture);
            g.DrawString(s, fText, Brushes.Black, plot.Left - 8 - g.MeasureString(s, fText).Width, y - 8);
        }
        // і по осі X
        for (double v = xMin; v <= xMax + xStep / 2; v += xStep)
        {
            float x = PX(v);
            if (miGrid.Checked) g.DrawLine(gridPen, x, plot.Top, x, plot.Bottom);
            g.DrawLine(Pens.Black, x, plot.Bottom, x, plot.Bottom + 4);
            string s = v.ToString("0.0#", CultureInfo.InvariantCulture);
            g.DrawString(s, fText, Brushes.Black, x - g.MeasureString(s, fText).Width / 2, plot.Bottom + 6);
        }

        // лінія y = 0, якщо вона в межах графіка
        if (yMin < 0 && yMax > 0)
            g.DrawLine(Pens.Gray, plot.Left, PY(0), plot.Right, PY(0));

        // осі зі стрілками
        using var axis = new Pen(Color.Black, 2) { CustomEndCap = new AdjustableArrowCap(4, 6) };
        g.DrawLine(axis, plot.Left, plot.Bottom, plot.Right + 14, plot.Bottom);
        g.DrawLine(axis, plot.Left, plot.Bottom, plot.Left, plot.Top - 14);
        g.DrawString("a", fTitle, Brushes.Black, plot.Right + 10, plot.Bottom + 6);
        g.DrawString("y", fTitle, Brushes.Black, plot.Left + 8, plot.Top + 2);

        // лінії по кожному x, обрізаємо по області графіка
        g.SetClip(Rectangle.Inflate(plot, 8, 8));
        for (int i = 0; i < xs.Length; i++)
        {
            var color = Colors[i % Colors.Length];
            var pts = new PointF[arr.Length];
            for (int j = 0; j < arr.Length; j++) pts[j] = new PointF(PX(arr[j]), PY(ys[i, j]));
            using var pen = new Pen(color, 2.5f);
            g.DrawLines(pen, pts);
            if (miMarks.Checked)
                foreach (var p in pts)
                {
                    g.FillEllipse(Brushes.White, p.X - 4, p.Y - 4, 8, 8);
                    g.DrawEllipse(pen, p.X - 4, p.Y - 4, 8, 8);
                }
            if (miValues.Checked)
                for (int j = 0; j < pts.Length; j++)
                {
                    using var b = new SolidBrush(color);
                    using var small = new Font("Segoe UI", 7.5f);
                    g.DrawString(ys[i, j].ToString("0.00", CultureInfo.InvariantCulture), small, b, pts[j].X - 10, pts[j].Y - 18);
                }
        }
        g.ResetClip();

        // рамка і легенда справа
        g.DrawRectangle(Pens.Silver, plot);
        int ly = plot.Top + 4;
        g.DrawString("Лінії:", fText, Brushes.Black, plot.Right + 24, ly);
        for (int i = 0; i < xs.Length; i++)
        {
            ly += 22;
            using var pen = new Pen(Colors[i % Colors.Length], 2.5f);
            g.DrawLine(pen, plot.Right + 24, ly + 8, plot.Right + 50, ly + 8);
            g.DrawString("x = " + xs[i].ToString(CultureInfo.InvariantCulture), fText, Brushes.Black, plot.Right + 56, ly);
        }
    }
}
